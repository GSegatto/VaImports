using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public interface IClienteRepository
{
    Task<List<Cliente>> ListarAsync();

    Task<Cliente?> ObterPorIdAsync(int id);

    Task<Cliente?> ObterPorUsuarioIdAsync(string usuarioId);

    Task<bool> ExisteEmailAsync(
        string email,
        int? ignorarId = null);

    Task<Cliente> AdicionarAsync(Cliente cliente);

    Task AtualizarAsync(Cliente cliente);

    Task RemoverAsync(Cliente cliente);
}