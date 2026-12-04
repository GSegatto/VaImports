using Microsoft.EntityFrameworkCore;
using VaImports.Api.Data;
using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public class CarrinhoRepository : ICarrinhoRepository
{
    private readonly AppDbContext _context;

    public CarrinhoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Carrinho?> ObterPorClienteIdAsync(int clienteId)
    {
        return await _context.Carrinhos
            .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
            .Include(c => c.Itens)
                .ThenInclude(i => i.VarianteProduto)
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId);
    }

    public async Task<Carrinho?> ObterPorIdAsync(int id)
    {
        return await _context.Carrinhos
            .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
            .Include(c => c.Itens)
                .ThenInclude(i => i.VarianteProduto)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AdicionarAsync(Carrinho carrinho)
    {
        await _context.Carrinhos.AddAsync(carrinho);
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
