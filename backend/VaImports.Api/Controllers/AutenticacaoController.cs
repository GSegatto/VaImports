using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using VaImports.Api.DTOs.Autenticacao;
using VaImports.Api.Services;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController : ControllerBase
{
    private const string NomeCookieRefresh = "vaimports_refresh";
    private const string CaminhoCookie = "/api/Autenticacao";

    private readonly IAutenticacaoService _autenticacaoService;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public AutenticacaoController(
        IAutenticacaoService autenticacaoService,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _autenticacaoService = autenticacaoService;
        _configuration = configuration;
        _environment = environment;
    }

    [HttpPost("cadastro")]
    public async Task<IActionResult> Cadastrar(
        [FromBody] CadastroUsuarioRequestDto dto)
    {
        var resultado =
            await _autenticacaoService.CadastrarAsync(dto);

        if (!resultado.Succeeded)
        {
            return BadRequest(new
            {
                mensagem = "Não foi possível cadastrar o usuário.",
                erros = new[]
                {
                    "Os dados informados não atendem aos requisitos de cadastro."
                }
            });
        }

        return Created("/api/Autenticacao/login", new
        {
            mensagem = "Usuário cadastrado com sucesso."
        });
    }

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto dto)
    {
        if (!OrigemPermitida())
        {
            return Forbid();
        }

        var resultado =
            await _autenticacaoService.LoginAsync(dto);

        if (resultado == null)
        {
            return Unauthorized(new
            {
                mensagem = "E-mail ou senha inválidos."
            });
        }

        DefinirCookieRefresh(resultado.RefreshToken);

        return Ok(resultado.Resposta);
    }

    [HttpPost("acessar-demonstracao")]
    [EnableRateLimiting("demo-login")]
    public async Task<IActionResult> AcessarDemonstracao()
    {
        if (!OrigemPermitida())
        {
            return Forbid();
        }

        var email = _configuration["DemoAccount:Email"];
        var senha = _configuration["DemoAccount:Password"];

        if (
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(senha)
        )
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new { mensagem = "A demonstração não está configurada." }
            );
        }

        var resultado = await _autenticacaoService.LoginAsync(
            new LoginRequestDto
            {
                Email = email,
                Senha = senha
            }
        );

        if (resultado == null)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new { mensagem = "Não foi possível iniciar a demonstração." }
            );
        }

        DefinirCookieRefresh(resultado.RefreshToken);

        return Ok(resultado.Resposta);
    }
    [HttpPost("refresh")]
    [EnableRateLimiting("refresh")]
    public async Task<IActionResult> Refresh()
    {
        if (!OrigemPermitida())
        {
            return Forbid();
        }

        if (!Request.Cookies.TryGetValue(
            NomeCookieRefresh,
            out var refreshToken) ||
            string.IsNullOrWhiteSpace(refreshToken))
        {
            ApagarCookieRefresh();

            return Unauthorized(new
            {
                mensagem = "Sessão de renovação não encontrada."
            });
        }

        var resultado =
            await _autenticacaoService.RenovarTokenAsync(refreshToken);

        if (resultado == null)
        {
            ApagarCookieRefresh();

            return Unauthorized(new
            {
                mensagem = "Sessão expirada ou inválida. Entre novamente."
            });
        }

        DefinirCookieRefresh(resultado.RefreshToken);

        return Ok(resultado.Resposta);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (!OrigemPermitida())
        {
            return Forbid();
        }

        if (Request.Cookies.TryGetValue(
            NomeCookieRefresh,
            out var refreshToken) &&
            !string.IsNullOrWhiteSpace(refreshToken))
        {
            await _autenticacaoService.RevogarRefreshTokenAsync(
                refreshToken);
        }

        ApagarCookieRefresh();

        return NoContent();
    }

    private void DefinirCookieRefresh(string refreshToken)
    {
        var opcoes = new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps || !_environment.IsDevelopment(),
            SameSite = SameSiteMode.Lax,
            Path = CaminhoCookie,
            MaxAge = TimeSpan.FromDays(7),
            IsEssential = true
        };

        Response.Cookies.Append(
            NomeCookieRefresh,
            refreshToken,
            opcoes);
    }

    private void ApagarCookieRefresh()
    {
        var opcoes = new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps || !_environment.IsDevelopment(),
            SameSite = SameSiteMode.Lax,
            Path = CaminhoCookie,
            IsEssential = true
        };

        Response.Cookies.Delete(
            NomeCookieRefresh,
            opcoes);
    }

    private bool OrigemPermitida()
    {
        var origem = Request.Headers.Origin.ToString();

        // Requisições sem Origin não são necessariamente de navegadores.
        if (string.IsNullOrWhiteSpace(origem))
            return true;

        var origemEsperada =
            _configuration["Frontend:Origin"];

        if (string.IsNullOrWhiteSpace(origemEsperada) &&
            _environment.IsDevelopment())
        {
            origemEsperada = "http://localhost:5173";
        }

        if (string.IsNullOrWhiteSpace(origemEsperada))
            return false;

        return string.Equals(
            origem.TrimEnd('/'),
            origemEsperada.TrimEnd('/'),
            StringComparison.OrdinalIgnoreCase);
    }
}