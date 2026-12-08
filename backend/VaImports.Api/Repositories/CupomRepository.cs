
using Microsoft.EntityFrameworkCore;
using VaImports.Api.Data;
using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public class CupomRepository : ICupomRepository
{
    private readonly AppDbContext _context;

    public CupomRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cupom>> ListarAsync()
    {
        return await _context.Cupons
            .AsNoTracking()
            .OrderBy(c => c.Codigo)
            .ToListAsync();
    }

    public async Task<Cupom?> ObterPorIdAsync(int id)
    {
        return await _context.Cupons
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Cupom?> ObterPorCodigoAsync(string codigo)
    {
        return await _context.Cupons
            .FirstOrDefaultAsync(c => c.Codigo == codigo);
    }

    public async Task AdicionarAsync(Cupom cupom)
    {
        await _context.Cupons.AddAsync(cupom);
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> RegistrarUtilizacaoAsync(int cupomId)
    {
        var linhasAfetadas = await _context.Cupons
            .Where(c =>
                c.Id == cupomId &&
                c.Ativo &&
                (
                    !c.LimiteUtilizacoes.HasValue ||
                    c.Utilizacoes < c.LimiteUtilizacoes.Value
                ))
            .ExecuteUpdateAsync(setters =>
                setters
                    .SetProperty(
                        c => c.Utilizacoes,
                        c => c.Utilizacoes + 1)
                    .SetProperty(
                        c => c.DataModificacao,
                        DateTime.UtcNow));

        return linhasAfetadas == 1;
    }
    public async Task<bool> LiberarUtilizacaoAsync(int cupomId)
    {
        var linhasAfetadas = await _context.Cupons
            .Where(c =>
                c.Id == cupomId &&
                c.Utilizacoes > 0)
            .ExecuteUpdateAsync(setters =>
                setters
                    .SetProperty(
                        c => c.Utilizacoes,
                        c => c.Utilizacoes - 1)
                    .SetProperty(
                        c => c.DataModificacao,
                        DateTime.UtcNow));

        return linhasAfetadas == 1;
    }
}