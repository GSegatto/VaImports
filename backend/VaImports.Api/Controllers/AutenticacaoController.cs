using Microsoft.AspNetCore.Mvc;
using VaImports.Api.DTOs.Autenticacao;
using VaImports.Api.Services;
using Microsoft.AspNetCore.RateLimiting;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController : ControllerBase
{
    private readonly IAutenticacaoService _autenticacaoService;

    public AutenticacaoController(
        IAutenticacaoService autenticacaoService)
    {
        _autenticacaoService = autenticacaoService;
    }

    // POST: api/Autenticacao/cadastro
    [HttpPost("cadastro")]
    public async Task<IActionResult> Cadastrar(
        [FromBody] CadastroUsuarioRequestDto dto)
    {
        var resultado = await _autenticacaoService.CadastrarAsync(dto);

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

    // POST: api/Autenticacao/login
    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto dto)
    {
        var resultado = await _autenticacaoService.LoginAsync(dto);

        if (resultado == null)
        {
            return Unauthorized(new
            {
                mensagem = "E-mail ou senha inválidos."
            });
        }

        return Ok(resultado);
    }
}