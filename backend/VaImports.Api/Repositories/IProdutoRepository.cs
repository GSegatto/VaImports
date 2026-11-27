using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public interface IProdutoRepository
{
    Task<List<Produto>> ListarAsync();

    Task<List<Produto>> FiltrarAsync(
        string? nome,
        int? categoriaId,
        decimal? precoMinimo,
        decimal? precoMaximo);

    Task<Produto?> ObterPorIdAsync(int id);

    Task<bool> ExisteNomeAsync(
        string nome,
        int? ignorarId = null);

    Task<Produto> AdicionarAsync(Produto produto);

    Task AtualizarAsync(Produto produto);

    Task RemoverAsync(Produto produto);

    Task<bool> BaixarEstoqueAsync(
        int produtoId,
        int quantidade);
}