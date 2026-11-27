
using Microsoft.EntityFrameworkCore;
using VaImports.Api.Data;
using VaImports.Api.Models;

namespace VaImports.Api.Repositories;

public class EnderecoRepository : IEnderecoRepository
{
    private readonly AppDbContext _context;

    public EnderecoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Endereco>> ListarPorClienteAsync(int clienteId)
    {
        return await _context.Enderecos
            .AsNoTracking()
            .Where(e => e.ClienteId == clienteId)
            .OrderByDescending(e => e.Principal)
            .ToListAsync();
    }

    public async Task<Endereco?> ObterPorIdAsync(int id)
    {
        return await _context.Enderecos
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Endereco> AdicionarAsync(Endereco endereco)
    {
        await _context.Enderecos.AddAsync(endereco);
        await _context.SaveChangesAsync();

        return endereco;
    }

    public async Task AtualizarAsync(Endereco endereco)
    {
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Endereco endereco)
    {
        _context.Enderecos.Remove(endereco);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverPrincipalPorClienteAsync(int clienteId)
    {
        var enderecos = await _context.Enderecos
            .Where(e => e.ClienteId == clienteId && e.Principal)
            .ToListAsync();

        foreach (var endereco in enderecos)
        {
            endereco.Principal = false;
        }

        await _context.SaveChangesAsync();
    }
}
