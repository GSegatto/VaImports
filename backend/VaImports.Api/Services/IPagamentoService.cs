using VaImports.Api.DTOs.Pagamentos;

namespace VaImports.Api.Services;

public interface IPagamentoService
{
    Task<PagamentoResponseDto?> CriarAsync(
        int clienteId,
        int pedidoId,
        CriarPagamentoRequestDto dto);

    Task<PagamentoResponseDto?> ObterPorPedidoIdAsync(
        int clienteId,
        int pedidoId);

    Task<PagamentoResponseDto?> ConfirmarSimulacaoAsync(
        int clienteId,
        int pedidoId);
}