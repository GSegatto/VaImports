
using VaImports.Api.DTOs.Pedidos;

namespace VaImports.Api.Services;

public interface IPedidoService
{
    Task<List<PedidoResponseDto>> ListarPorClienteAsync(int clienteId);

    Task<PedidoResponseDto?> ObterPorIdAsync(int clienteId, int pedidoId);

    Task<PedidoResponseDto?> CriarAsync(
        int clienteId,
        CriarPedidoRequestDto dto);
}
