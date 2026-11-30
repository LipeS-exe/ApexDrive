using ApexDrive.Data;
using ApexDrive.Models;
using ApexDrive.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApexDrive.Repositories.Implementations;

// Única classe do módulo que conversa com o banco (através do AppDbContext)
public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _context;

    public ClienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> ListarAsync()
    {
        return await _context.Clientes.ToListAsync();
    }

    public async Task<Cliente?> ObterPorIdAsync(int id)
    {
        // Include traz junto o histórico de propostas do cliente (1:N) - RF04
        return await _context.Clientes
            .Include(c => c.Propostas)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> CpfExisteAsync(string cpf, int? idIgnorado)
    {
        // idIgnorado serve para o PUT: o próprio cliente pode manter o CPF dele
        return await _context.Clientes
            .AnyAsync(c => c.Cpf == cpf && c.Id != idIgnorado);
    }

    public async Task AdicionarAsync(Cliente cliente)
    {
        await _context.Clientes.AddAsync(cliente);
    }

    public void Remover(Cliente cliente)
    {
        _context.Clientes.Remove(cliente);
    }

    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }
}
