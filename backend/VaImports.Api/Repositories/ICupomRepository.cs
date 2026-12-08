using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public interface ICupomRepository
{
    Task<List<Cupom>> ListarAsync();

    Task<Cupom?> ObterPorIdAsync(int id);

    Task<Cupom?> ObterPorCodigoAsync(string codigo);

    Task AdicionarAsync(Cupom cupom);

    Task SalvarAlteracoesAsync();

    Task<bool> RegistrarUtilizacaoAsync(int cupomId);

    Task<bool> LiberarUtilizacaoAsync(int cupomId);
}