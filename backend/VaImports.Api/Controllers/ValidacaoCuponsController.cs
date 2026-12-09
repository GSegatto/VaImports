using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VaImports.Api.DTOs.Cupons;
using VaImports.Api.Services;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Cliente")]
public class ValidacaoCuponsController : ControllerBase
{
    private readonly ICupomService _cupomService;
    private readonly IClienteService _clienteService;

    public ValidacaoCuponsController(
        ICupomService cupomService,
        IClienteService clienteService)
    {
        _cupomService = cupomService;
        _clienteService = clienteService;
    }

    [HttpPost("validar-demonstracao")]
    public async Task<IActionResult> ValidarDemonstracao(
        [FromBody] ValidarCupomDemonstracaoRequestDto dto)
    {
        if (!User.HasClaim("demonstracao", "true"))
        {
            return Forbid();
        }

        try
        {
            var resultado =
                await _cupomService.ValidarParaDemonstracaoAsync(
                    dto.Codigo,
                    dto.Itens);

            return Ok(resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }
    [HttpPost("validar")]
    public async Task<IActionResult> Validar(
        [FromBody] ValidarCupomRequestDto dto)
    {
        var usuarioId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(usuarioId))
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não identificado."
            });
        }

        var cliente = await _clienteService.ObterPorUsuarioIdAsync(
            usuarioId);

        if (cliente is null)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });
        }

        try
        {
            var resultado =
                await _cupomService.ValidarParaClienteAsync(
                    cliente.Id,
                    dto.Codigo);

            return Ok(resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }
}