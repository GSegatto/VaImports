using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaImports.Api.DTOs.Cupons;
using VaImports.Api.Services;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class CuponsController : ControllerBase
{
    private readonly ICupomService _cupomService;

    public CuponsController(
        ICupomService cupomService)
    {
        _cupomService = cupomService;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var cupons =
            await _cupomService.ListarAsync();

        return Ok(cupons);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(
        int id)
    {
        var cupom =
            await _cupomService.ObterPorIdAsync(id);

        if (cupom is null)
        {
            return NotFound(new
            {
                mensagem = "Cupom não encontrado."
            });
        }

        return Ok(cupom);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] CriarCupomRequestDto dto)
    {
        try
        {
            var cupom =
                await _cupomService.CriarAsync(dto);

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = cupom.Id },
                cupom);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(
        int id,
        [FromBody] CriarCupomRequestDto dto)
    {
        try
        {
            var atualizado =
                await _cupomService.AtualizarAsync(
                    id,
                    dto);

            if (!atualizado)
            {
                return NotFound(new
                {
                    mensagem = "Cupom não encontrado."
                });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> AlterarStatus(
        int id,
        [FromQuery] bool ativo)
    {
        var atualizado =
            await _cupomService.AlterarStatusAsync(
                id,
                ativo);

        if (!atualizado)
        {
            return NotFound(new
            {
                mensagem = "Cupom não encontrado."
            });
        }

        return NoContent();
    }
}