using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public interface IPagamentoRepository
{
    Task<Pagamento?> ObterPorPedidoIdAsync(int pedidoId);

    Task<Pagamento?> ObterPorPedidoIdParaAtualizacaoAsync(int pedidoId);

    Task<Pagamento?> ObterPorIdAsync(int id);

    Task AdicionarAsync(Pagamento pagamento);

    Task SalvarAlteracoesAsync();
}