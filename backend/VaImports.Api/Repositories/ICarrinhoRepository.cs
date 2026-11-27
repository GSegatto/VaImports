using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public interface ICarrinhoRepository
{
    Task<Carrinho?> ObterPorClienteIdAsync(int clienteId);

    Task<Carrinho?> ObterPorIdAsync(int id);

    Task AdicionarAsync(Carrinho carrinho);

    Task SalvarAlteracoesAsync();
}