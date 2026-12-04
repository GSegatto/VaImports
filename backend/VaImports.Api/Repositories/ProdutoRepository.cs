using Microsoft.EntityFrameworkCore;
using VaImports.Api.Data;
using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _context;

    public ProdutoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Produto>> ListarAsync()
    {
        return await _context.Produtos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Variantes)
            .Include(p => p.Imagens)
            .ToListAsync();
    }

    public async Task<List<Produto>> FiltrarAsync(
        string? nome,
        int? categoriaId,
        decimal? precoMinimo,
        decimal? precoMaximo)
    {
        var query = _context.Produtos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Variantes)
            .Include(p => p.Imagens)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(nome))
        {
            query = query.Where(p => p.Nome.Contains(nome));
        }

        if (categoriaId.HasValue)
        {
            query = query.Where(
                p => p.CategoriaId == categoriaId.Value);
        }

        if (precoMinimo.HasValue)
        {
            query = query.Where(p =>
                (
                    p.Variantes.Any(v => v.Ativo)
                        ? p.Variantes
                            .Where(v => v.Ativo)
                            .Min(v => (decimal?)v.Preco)
                        : p.Preco
                ) >= precoMinimo.Value);
        }

        if (precoMaximo.HasValue)
        {
            query = query.Where(p =>
                (
                    p.Variantes.Any(v => v.Ativo)
                        ? p.Variantes
                            .Where(v => v.Ativo)
                            .Min(v => (decimal?)v.Preco)
                        : p.Preco
                ) <= precoMaximo.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<Produto?> ObterPorIdAsync(int id)
    {
        return await _context.Produtos
            .Include(p => p.Categoria)
            .Include(p => p.Variantes)
            .Include(p => p.Imagens)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> ExisteNomeAsync(
        string nome,
        int? ignorarId = null)
    {
        var nomeNormalizado = nome.Trim().ToLower();

        return await _context.Produtos
            .AnyAsync(p =>
                p.Nome.Trim().ToLower() == nomeNormalizado &&
                (!ignorarId.HasValue ||
                 p.Id != ignorarId.Value));
    }

    public async Task<Produto> AdicionarAsync(Produto produto)
    {
        await _context.Produtos.AddAsync(produto);
        await _context.SaveChangesAsync();

        return produto;
    }

    public async Task AtualizarAsync(Produto produto)
    {
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Produto produto)
    {
        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> BaixarEstoqueAsync(
        int produtoId,
        int quantidade)
    {
        if (quantidade <= 0)
            return false;

        var linhasAfetadas = await _context.Produtos
            .Where(p =>
                p.Id == produtoId &&
                p.Estoque >= quantidade)
            .ExecuteUpdateAsync(setters =>
                setters
                    .SetProperty(
                        p => p.Estoque,
                        p => p.Estoque - quantidade)
                    .SetProperty(
                        p => p.DataModificacao,
                        DateTime.UtcNow));

        return linhasAfetadas == 1;
    }
}

