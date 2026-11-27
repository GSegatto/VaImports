
using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public interface IPedidoRepository
{
    Task<List<Pedido>> ListarPorClienteAsync(int clienteId);

    Task<Pedido?> ObterPorIdAsync(int pedidoId);

    Task AdicionarAsync(Pedido pedido);

    Task SalvarAlteracoesAsync();

    Task<Pedido?> ObterPorIdParaAtualizacaoAsync(int pedidoId);
}
