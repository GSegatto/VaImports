
using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public interface ICategoriaRepository
{
    Task<List<Categoria>> ListarAsync();

    Task<Categoria?> ObterPorIdAsync(int id);

    Task<bool> ExisteNomeAsync(string nome, int? ignorarId = null);

    Task<Categoria> AdicionarAsync(Categoria categoria);

    Task AtualizarAsync(Categoria categoria);

    Task RemoverAsync(Categoria categoria);
}
