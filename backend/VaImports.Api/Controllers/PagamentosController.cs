using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VaImports.Api.DTOs.Pagamentos;
using VaImports.Api.Services;

namespace VaImports.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Cliente")]
public class PagamentosController : ControllerBase
{
    private readonly IPagamentoService _pagamentoService;
    private readonly IClienteService _clienteService;
    private readonly IWebHostEnvironment _environment;

    public PagamentosController(
        IPagamentoService pagamentoService,
        IClienteService clienteService,
        IWebHostEnvironment environment)
    {
        _pagamentoService = pagamentoService;
        _clienteService = clienteService;
        _environment = environment;
    }

    [Authorize(Policy = "NaoDemonstracao")]
    [HttpPost("{pedidoId:int}")]
    public async Task<IActionResult> Criar(
        int pedidoId,
        [FromBody] CriarPagamentoRequestDto dto)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });

        var pagamento = await _pagamentoService.CriarAsync(
            clienteId.Value,
            pedidoId,
            dto);

        if (pagamento == null)
            return BadRequest(new
            {
                mensagem = "Não foi possível criar o Pix. Verifique o pedido e o método informado. Nesta versão, somente Pix está disponível."
            });

        return CreatedAtAction(
            nameof(ObterPorPedidoId),
            new { pedidoId },
            pagamento);
    }

    [HttpGet("pedido/{pedidoId:int}")]
    public async Task<IActionResult> ObterPorPedidoId(int pedidoId)
    {
        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });

        var pagamento = await _pagamentoService.ObterPorPedidoIdAsync(
            clienteId.Value,
            pedidoId);

        if (pagamento == null)
            return NotFound(new
            {
                mensagem = "Pagamento não encontrado."
            });

        return Ok(pagamento);
    }

    [Authorize(Policy = "NaoDemonstracao")]
    [HttpPost("{pedidoId:int}/simular-confirmacao")]
    public async Task<IActionResult> ConfirmarSimulacao(int pedidoId)
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        var clienteId = await ObterClienteIdAsync();

        if (clienteId == null)
            return Unauthorized(new
            {
                mensagem = "Usuário não está vinculado a um cliente."
            });

        var pagamento = await _pagamentoService.ConfirmarSimulacaoAsync(
            clienteId.Value,
            pedidoId);

        if (pagamento == null)
            return BadRequest(new
            {
                mensagem = "Não foi possível confirmar a simulação deste pagamento."
            });

        return Ok(pagamento);
    }

    private async Task<int?> ObterClienteIdAsync()
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(usuarioId))
            return null;

        var cliente = await _clienteService.ObterPorUsuarioIdAsync(usuarioId);

        return cliente?.Id;
    }
}