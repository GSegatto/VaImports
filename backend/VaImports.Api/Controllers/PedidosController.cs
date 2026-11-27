
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VaImports.Api.DTOs.Pedidos;
using VaImports.Api.Services;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Cliente")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;
    private readonly IClienteService _clienteService;

    public PedidosController(
        IPedidoService pedidoService,
        IClienteService clienteService)
    {
        _pedidoService = pedidoService;
        _clienteService = clienteService;
    }

    // GET: api/Pedidos
    // Lista os pedidos do cliente autenticado.
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });

        var pedidos = await _pedidoService.ListarPorClienteAsync(
            clienteId.Value);

        return Ok(pedidos);
    }

    // GET: api/Pedidos/1
    // Consulta um pedido específico do cliente.
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });

        var pedido = await _pedidoService.ObterPorIdAsync(
            clienteId.Value, id);

        if (pedido == null)
            return NotFound(new
            {
                mensagem = "Pedido não encontrado."
            });

        return Ok(pedido);
    }

    // POST: api/Pedidos
    // Finaliza a compra utilizando o carrinho do cliente.
    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] CriarPedidoRequestDto dto)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });

        var pedido = await _pedidoService.CriarAsync(
            clienteId.Value, dto);

        if (pedido == null)
            return BadRequest(new
            {
                mensagem = "Não foi possível criar o pedido. Verifique o endereço, o carrinho e o estoque dos produtos."
            });

        return CreatedAtAction(
            nameof(ObterPorId),
            new { id = pedido.Id },
            pedido);
    }

    // Obtém o cliente relacionado ao usuário autenticado.
    private async Task<int?> ObterClienteIdAsync()
    {
        var usuarioId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(usuarioId))
            return null;

        var cliente = await _clienteService.ObterPorUsuarioIdAsync(
            usuarioId);

        return cliente?.Id;
    }
}
