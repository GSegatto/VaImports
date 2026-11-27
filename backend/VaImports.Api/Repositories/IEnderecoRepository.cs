
using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public interface IEnderecoRepository
{
    Task<List<Endereco>> ListarPorClienteAsync(int clienteId);

    Task<Endereco?> ObterPorIdAsync(int id);

    Task<Endereco> AdicionarAsync(Endereco endereco);

    Task AtualizarAsync(Endereco endereco);

    Task RemoverAsync(Endereco endereco);

    Task RemoverPrincipalPorClienteAsync(int clienteId);
}
