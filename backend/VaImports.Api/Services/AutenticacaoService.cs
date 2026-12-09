using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using VaImports.Api.Data;
using VaImports.Api.DTOs.Autenticacao;
using VaImports.Api.Models;

namespace VaImports.Api.Services;

public class AutenticacaoService : IAutenticacaoService
{
    private const int DuracaoRefreshTokenDias = 7;

    private readonly UserManager<Usuario> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly SignInManager<Usuario> _signInManager;

    public AutenticacaoService(
        UserManager<Usuario> userManager,
        RoleManager<IdentityRole> roleManager,
        SignInManager<Usuario> signInManager,
        AppDbContext context,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
        _context = context;
        _configuration = configuration;
    }

    public async Task<IdentityResult> CadastrarAsync(
        CadastroUsuarioRequestDto dto)
    {
        await using var transacao =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var funcaoExiste =
                await _roleManager.RoleExistsAsync("Cliente");

            if (!funcaoExiste)
            {
                var resultadoFuncao =
                    await _roleManager.CreateAsync(
                        new IdentityRole("Cliente"));

                if (!resultadoFuncao.Succeeded)
                {
                    await transacao.RollbackAsync();
                    return resultadoFuncao;
                }
            }

            var email = dto.Email.Trim().ToLowerInvariant();

            var usuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                Email = email,
                UserName = email,
                DataCriacao = DateTime.UtcNow
            };

            var resultadoCadastro =
                await _userManager.CreateAsync(usuario, dto.Senha);

            if (!resultadoCadastro.Succeeded)
            {
                await transacao.RollbackAsync();
                return resultadoCadastro;
            }

            var resultadoFuncaoCliente =
                await _userManager.AddToRoleAsync(usuario, "Cliente");

            if (!resultadoFuncaoCliente.Succeeded)
            {
                await transacao.RollbackAsync();
                return resultadoFuncaoCliente;
            }

            var cliente = new Cliente
            {
                Nome = usuario.Nome,
                Email = usuario.Email ?? string.Empty,
                Telefone = dto.Telefone.Trim(),
                UsuarioId = usuario.Id,
                DataCriacao = DateTime.UtcNow
            };

            _context.Clientes.Add(cliente);

            await _context.SaveChangesAsync();
            await transacao.CommitAsync();

            return IdentityResult.Success;
        }
        catch
        {
            await transacao.RollbackAsync();
            throw;
        }
    }

    public async Task<AutenticacaoResultado?> LoginAsync(
        LoginRequestDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var usuario =
            await _userManager.FindByEmailAsync(email);

        if (usuario == null)
            return null;

        var resultadoLogin =
            await _signInManager.CheckPasswordSignInAsync(
                usuario,
                dto.Senha,
                lockoutOnFailure: true);

        if (!resultadoLogin.Succeeded)
            return null;

        var funcoes =
            await _userManager.GetRolesAsync(usuario);

        if (!await UsuarioPodeAcessarAsync(usuario, funcoes))
            return null;

        var familiaId = Guid.NewGuid();

        var refreshToken = CriarRefreshToken(
            usuario.Id,
            familiaId);

        _context.RefreshTokens.Add(refreshToken.Registro);

        await _context.SaveChangesAsync();

        var resposta = GerarRespostaLogin(usuario, funcoes);

        return new AutenticacaoResultado(
            resposta,
            refreshToken.Token);
    }

    public async Task<AutenticacaoResultado?> RenovarTokenAsync(
        string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return null;

        var hash = CalcularHash(refreshToken);

        await using var transacao =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            var registro = await _context.RefreshTokens
                .FirstOrDefaultAsync(r => r.TokenHash == hash);

            if (registro == null)
            {
                await transacao.CommitAsync();
                return null;
            }

            var agora = DateTime.UtcNow;

            if (registro.RevogadoEmUtc.HasValue)
            {
                var tokensDaFamilia = await _context.RefreshTokens
                    .Where(r => r.FamiliaId == registro.FamiliaId)
                    .ToListAsync();

                foreach (var token in tokensDaFamilia)
                {
                    if (!token.RevogadoEmUtc.HasValue)
                        token.RevogadoEmUtc = agora;
                }

                await _context.SaveChangesAsync();
                await transacao.CommitAsync();

                return null;
            }

            if (registro.ExpiraEmUtc <= agora)
            {
                registro.RevogadoEmUtc = agora;

                await _context.SaveChangesAsync();
                await transacao.CommitAsync();

                return null;
            }

            var usuario =
                await _userManager.FindByIdAsync(registro.UsuarioId);

            if (usuario == null)
            {
                await RevogarFamiliaAsync(registro.FamiliaId, agora);
                await transacao.CommitAsync();
                return null;
            }

            var funcoes =
                await _userManager.GetRolesAsync(usuario);

            if (!await UsuarioPodeAcessarAsync(usuario, funcoes))
            {
                await RevogarFamiliaAsync(registro.FamiliaId, agora);
                await transacao.CommitAsync();
                return null;
            }

            var novoRefreshToken = CriarRefreshToken(
                usuario.Id,
                registro.FamiliaId);

            registro.RevogadoEmUtc = agora;
            registro.SubstituidoPorTokenHash =
                novoRefreshToken.Registro.TokenHash;

            _context.RefreshTokens.Add(novoRefreshToken.Registro);

            await _context.SaveChangesAsync();
            await transacao.CommitAsync();

            var resposta = GerarRespostaLogin(usuario, funcoes);

            return new AutenticacaoResultado(
                resposta,
                novoRefreshToken.Token);
        }
        catch
        {
            await transacao.RollbackAsync();
            throw;
        }
    }

    public async Task RevogarRefreshTokenAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return;

        var hash = CalcularHash(refreshToken);

        var registro = await _context.RefreshTokens
            .FirstOrDefaultAsync(r => r.TokenHash == hash);

        if (registro == null || registro.RevogadoEmUtc.HasValue)
            return;

        registro.RevogadoEmUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    private async Task<bool> UsuarioPodeAcessarAsync(
        Usuario usuario,
        IList<string> funcoes)
    {
        if (funcoes.Contains("Cliente") &&
            !funcoes.Contains("Administrador"))
        {
            return await _context.Clientes.AnyAsync(c =>
                c.UsuarioId == usuario.Id &&
                c.Ativo);
        }

        return true;
    }

    private async Task RevogarFamiliaAsync(
        Guid familiaId,
        DateTime agora)
    {
        var tokens = await _context.RefreshTokens
            .Where(r => r.FamiliaId == familiaId)
            .ToListAsync();

        foreach (var token in tokens)
        {
            if (!token.RevogadoEmUtc.HasValue)
                token.RevogadoEmUtc = agora;
        }

        await _context.SaveChangesAsync();
    }

    private (string Token, RefreshToken Registro) CriarRefreshToken(
        string usuarioId,
        Guid familiaId)
    {
        var token = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(64))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        var agora = DateTime.UtcNow;

        var registro = new RefreshToken
        {
            UsuarioId = usuarioId,
            TokenHash = CalcularHash(token),
            FamiliaId = familiaId,
            CriadoEmUtc = agora,
            ExpiraEmUtc = agora.AddDays(DuracaoRefreshTokenDias)
        };

        return (token, registro);
    }

    private static string CalcularHash(string token)
    {
        var bytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(bytes);
    }

    private LoginResponseDto GerarRespostaLogin(
        Usuario usuario,
        IList<string> funcoes)
    {
        var claims = new List<Claim>
        {
            new(
                ClaimTypes.NameIdentifier,
                usuario.Id),

            new(
                ClaimTypes.Name,
                usuario.Nome),

            new(
                ClaimTypes.Email,
                usuario.Email ?? string.Empty)
        };

        var emailDemonstracao =
            _configuration["DemoAccount:Email"];

        if (
            !string.IsNullOrWhiteSpace(emailDemonstracao) &&
            string.Equals(
                usuario.Email?.Trim(),
                emailDemonstracao.Trim(),
                StringComparison.OrdinalIgnoreCase)
        )
        {
            claims.Add(
                new Claim("demonstracao", "true"));
        }
        foreach (var funcao in funcoes)
        {
            claims.Add(
                new Claim(ClaimTypes.Role, funcao));
        }

        var chave =
            _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Chave JWT não configurada.");

        var emissor =
            _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "Emissor JWT não configurado.");

        var publico =
            _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "Público JWT não configurado.");

        var expiracao = DateTime.UtcNow.AddHours(2);

        var chaveSeguranca = new SymmetricSecurityKey(
            Convert.FromBase64String(chave));

        var credenciais = new SigningCredentials(
            chaveSeguranca,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: emissor,
            audience: publico,
            claims: claims,
            expires: expiracao,
            signingCredentials: credenciais);

        var tokenGerado =
            new JwtSecurityTokenHandler().WriteToken(token);

        return new LoginResponseDto
        {
            Token = tokenGerado,
            Expiracao = expiracao,
            Nome = usuario.Nome,
            Email = usuario.Email ?? string.Empty
        };
    }
}