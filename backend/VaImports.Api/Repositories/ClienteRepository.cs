
using Microsoft.EntityFrameworkCore;
using VaImports.Api.Data;
using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> ListarAsync()
    {
        return await _context.Clientes
            .AsNoTracking()
            .Where(c => c.Ativo)
            .Include(c => c.Enderecos)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<Cliente?> ObterPorIdAsync(int id)
    {
        return await _context.Clientes
            .Include(c => c.Enderecos)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Cliente?> ObterPorUsuarioIdAsync(string usuarioId)
    {
        return await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Ativo);
    }

    public async Task<bool> ExisteEmailAsync(
        string email,
        int? ignorarId = null)
    {
        var emailNormalizado = email.Trim().ToLower();

        return await _context.Clientes
            .AnyAsync(c =>
                c.Ativo &&
                c.Email.Trim().ToLower() == emailNormalizado &&
                (!ignorarId.HasValue || c.Id != ignorarId.Value));
    }

    public async Task<Cliente> AdicionarAsync(Cliente cliente)
    {
        await _context.Clientes.AddAsync(cliente);
        await _context.SaveChangesAsync();

        return cliente;
    }

    public async Task AtualizarAsync(Cliente cliente)
    {
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Cliente cliente)
    {
        cliente.Ativo = false;
        cliente.DataModificacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }
}
