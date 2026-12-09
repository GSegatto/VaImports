using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VaImports.Api.DTOs.Pedidos;
using VaImports.Api.Models;
using VaImports.Api.Services;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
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
    [Authorize(Roles = "Cliente")]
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

    // GET: api/Pedidos/admin
    // Lista todos os pedidos para o administrador.
    [HttpGet("admin")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ListarParaAdmin()
    {
        var pedidos = await _pedidoService.ListarTodosParaAdminAsync();

        return Ok(pedidos);
    }

    // PUT: api/Pedidos/admin/1/status
    // Atualiza o status de um pedido.
    [HttpPut("admin/{id:int}/status")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> AtualizarStatus(
        int id,
        [FromBody] AtualizarStatusPedidoRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Status) ||
            !Enum.TryParse<PedidoStatus>(
                dto.Status,
                true,
                out var novoStatus) ||
            !Enum.IsDefined(typeof(PedidoStatus), novoStatus))
        {
            return BadRequest(new
            {
                mensagem = "Status informado inválido."
            });
        }

        var pedido = await _pedidoService.AtualizarStatusAsync(
            id,
            novoStatus);

        if (pedido == null)
        {
            return BadRequest(new
            {
                mensagem = "Pedido não encontrado ou transição de status não permitida."
            });
        }

        return Ok(pedido);
    }

    // GET: api/Pedidos/1
    // Consulta um pedido específico do cliente.
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });

        var pedido = await _pedidoService.ObterPorIdAsync(
            clienteId.Value,
            id);

        if (pedido == null)
            return NotFound(new
            {
                mensagem = "Pedido não encontrado."
            });

        return Ok(pedido);
    }

    // POST: api/Pedidos
    // Finaliza a compra utilizando o carrinho do cliente.
    [Authorize(Policy = "NaoDemonstracao")]
    [HttpPost]
    [Authorize(Roles = "Cliente")]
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
            clienteId.Value,
            dto);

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
    // DELETE: api/Pedidos/1
    // Permite ao cliente cancelar somente seus proprios pedidos pendentes.
    [Authorize(Policy = "NaoDemonstracao")]
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> Cancelar(int id)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
            return Unauthorized(new
            {
                mensagem = "Usuario nao esta vinculado a um cliente."
            });

        var pedidoExistente = await _pedidoService.ObterPorIdAsync(
            clienteId.Value,
            id);

        if (pedidoExistente == null)
            return NotFound(new
            {
                mensagem = "Pedido nao encontrado."
            });

        var pedidoCancelado = await _pedidoService.AtualizarStatusAsync(
            id,
            PedidoStatus.Cancelado);

        if (pedidoCancelado == null)
            return Conflict(new
            {
                mensagem = "Este pedido nao pode mais ser cancelado. Apenas pedidos pendentes podem ser cancelados."
            });

        return Ok(pedidoCancelado);
    }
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