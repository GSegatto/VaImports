using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VaImports.Api.DTOs;
using VaImports.Api.Services;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/Enderecos")]
[Authorize(Roles = "Cliente")]
public class EnderecosController : ControllerBase
{
    private readonly IEnderecoService _service;
    private readonly IClienteService _clienteService;

    public EnderecosController(
        IEnderecoService service,
        IClienteService clienteService)
    {
        _service = service;
        _clienteService = clienteService;
    }

    // GET: api/Enderecos
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });
        }

        var enderecos = await _service.ListarPorClienteAsync(
            clienteId.Value);

        return Ok(enderecos);
    }

    // GET: api/Enderecos/{enderecoId}
    [HttpGet("{enderecoId:int}")]
    public async Task<IActionResult> ObterPorId(int enderecoId)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });
        }

        var endereco = await _service.ObterPorIdAsync(
            clienteId.Value,
            enderecoId);

        if (endereco == null)
        {
            return NotFound(new
            {
                mensagem = "Endereço não encontrado."
            });
        }

        return Ok(endereco);
    }

    // POST: api/Enderecos
    [Authorize(Policy = "NaoDemonstracao")]
    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] EnderecoRequestDto dto)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });
        }

        var endereco = await _service.CriarAsync(
            clienteId.Value,
            dto);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { enderecoId = endereco.Id },
            endereco);
    }

    // PUT: api/Enderecos/{enderecoId}
    [Authorize(Policy = "NaoDemonstracao")]
    [HttpPut("{enderecoId:int}")]
    public async Task<IActionResult> Atualizar(
        int enderecoId,
        [FromBody] EnderecoRequestDto dto)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });
        }

        var endereco = await _service.AtualizarAsync(
            clienteId.Value,
            enderecoId,
            dto);

        if (endereco == null)
        {
            return NotFound(new
            {
                mensagem = "Endereço não encontrado."
            });
        }

        return Ok(endereco);
    }

    // DELETE: api/Enderecos/{enderecoId}
    [Authorize(Policy = "NaoDemonstracao")]
    [HttpDelete("{enderecoId:int}")]
    public async Task<IActionResult> Remover(int enderecoId)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });
        }

        var removido = await _service.RemoverAsync(
            clienteId.Value,
            enderecoId);

        if (!removido)
        {
            return NotFound(new
            {
                mensagem = "Endereço não encontrado."
            });
        }

        return NoContent();
    }

    private async Task<int?> ObterClienteIdAsync()
    {
        var usuarioId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(usuarioId))
        {
            return null;
        }

        var cliente =
            await _clienteService.ObterPorUsuarioIdAsync(usuarioId);

        return cliente?.Id;
    }
}