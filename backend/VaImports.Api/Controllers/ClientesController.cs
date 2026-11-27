using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VaImports.Api.DTOs;
using VaImports.Api.Services;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClienteResponseDto>>> Listar()
    {
        var clientes = await _service.ListarAsync();

        return Ok(clientes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteResponseDto>> ObterPorId(int id)
    {
        var cliente = await _service.ObterPorIdAsync(id);

        if (cliente is null)
        {
            return NotFound(new
            {
                mensagem = "Cliente não encontrado."
            });
        }

        return Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponseDto>> Criar(
        ClienteRequestDto dto)
    {
        try
        {
            var cliente = await _service.CriarAsync(dto);

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = cliente.Id },
                cliente
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClienteResponseDto>> Atualizar(
        int id,
        ClienteRequestDto dto)
    {
        try
        {
            var cliente = await _service.AtualizarAsync(id, dto);

            if (cliente is null)
            {
                return NotFound(new
                {
                    mensagem = "Cliente não encontrado."
                });
            }

            return Ok(cliente);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id)
    {
        var removido = await _service.RemoverAsync(id);

        if (!removido)
        {
            return NotFound(new
            {
                mensagem = "Cliente não encontrado."
            });
        }

        return NoContent();
    }
}
