using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using VaImports.Api.Data;
using VaImports.Api.DTOs.Autenticacao;
using VaImports.Api.Models;

namespace VaImports.Api.Services;

public class AutenticacaoService : IAutenticacaoService
{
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
                        new IdentityRole("Cliente")
                    );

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
                await _userManager.CreateAsync(
                    usuario,
                    dto.Senha
                );

            if (!resultadoCadastro.Succeeded)
            {
                await transacao.RollbackAsync();

                return resultadoCadastro;
            }

            var resultadoFuncaoCliente =
                await _userManager.AddToRoleAsync(
                    usuario,
                    "Cliente"
                );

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

    public async Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var usuario =
            await _userManager.FindByEmailAsync(email);

        if (usuario == null)
        {
            return null;
        }

        var resultadoLogin =
            await _signInManager.CheckPasswordSignInAsync(
                usuario,
                dto.Senha,
                lockoutOnFailure: true
            );

        if (!resultadoLogin.Succeeded)
        {
            return null;
        }

        var funcoes =
            await _userManager.GetRolesAsync(usuario);

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.Id
            ),

            new Claim(
                ClaimTypes.Name,
                usuario.Nome
            ),

            new Claim(
                ClaimTypes.Email,
                usuario.Email ?? string.Empty
            )
        };

        foreach (var funcao in funcoes)
        {
            claims.Add(
                new Claim(
                    ClaimTypes.Role,
                    funcao
                )
            );
        }

        var chave =
            _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Chave JWT não configurada."
            );

        var emissor =
            _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "Emissor JWT não configurado."
            );

        var publico =
            _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "Público JWT não configurado."
            );

        var expiracao =
            DateTime.UtcNow.AddHours(2);

        var chaveSeguranca =
            new SymmetricSecurityKey(
                Convert.FromBase64String(chave)
            );

        var credenciais =
            new SigningCredentials(
                chaveSeguranca,
                SecurityAlgorithms.HmacSha256
            );

        var token =
            new JwtSecurityToken(
                issuer: emissor,
                audience: publico,
                claims: claims,
                expires: expiracao,
                signingCredentials: credenciais
            );

        var tokenGerado =
            new JwtSecurityTokenHandler()
                .WriteToken(token);

        return new LoginResponseDto
        {
            Token = tokenGerado,
            Expiracao = expiracao,
            Nome = usuario.Nome,
            Email = usuario.Email ?? string.Empty
        };
    }
}