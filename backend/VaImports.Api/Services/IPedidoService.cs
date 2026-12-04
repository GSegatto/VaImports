using VaImports.Api.DTOs.Pedidos;
using VaImports.Api.Models;

namespace VaImports.Api.Services;

public interface IPedidoService
{
    Task<List<PedidoResponseDto>> ListarPorClienteAsync(int clienteId);

    Task<PedidoResponseDto?> ObterPorIdAsync(int clienteId, int pedidoId);

    Task<PedidoResponseDto?> CriarAsync(
        int clienteId,
        CriarPedidoRequestDto dto);

    Task<List<PedidoAdminResponseDto>> ListarTodosParaAdminAsync();

    Task<PedidoResponseDto?> AtualizarStatusAsync(
        int pedidoId,
        PedidoStatus novoStatus);
}