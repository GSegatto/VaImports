using Microsoft.EntityFrameworkCore;
using VaImports.Api.Data;
using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly AppDbContext _context;

    public PedidoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Pedido>> ListarPorClienteAsync(int clienteId)
    {
        return await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .Where(p => p.ClienteId == clienteId)
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync();
    }

    public async Task<List<Pedido>> ListarTodosAsync()
    {
        return await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Cliente)
                .ThenInclude(c => c.Usuario)
            .Include(p => p.Itens)
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync();
    }

    public async Task<Pedido?> ObterPorIdAsync(int pedidoId)
    {
        return await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(p => p.Id == pedidoId);
    }

    public async Task<Pedido?> ObterPorIdParaAtualizacaoAsync(int pedidoId)
    {
        return await _context.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == pedidoId);
    }

    public async Task AdicionarAsync(Pedido pedido)
    {
        await _context.Pedidos.AddAsync(pedido);
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _context.SaveChangesAsync();
    }
}