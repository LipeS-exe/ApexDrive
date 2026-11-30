using ApexDrive.Data;
using ApexDrive.Models;
using ApexDrive.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace ApexDrive.Repositories.Implementations;

public class PropostaRepository : IPropostaRepository
{
    private readonly AppDbContext _context;
    public PropostaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PropostaVenda>> ListarAsync()
    {
        // Include traz junto o veículo de cada proposta

        return await _context.Propostas
            .Include(p => p.Veiculo)
            .ToListAsync();
    }

    public async Task<PropostaVenda?> ObterPorIdAsync(int id)
    {
        return await _context.Propostas
            .Include(p => p.Veiculo)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Veiculo?> ObterVeiculoAsync(int veiculoId)
    {
        return await _context.Veiculos
            .FirstOrDefaultAsync(v => v.Id == veiculoId);
    }

    public async Task AdicionarAsync(PropostaVenda proposta)
    {
        await _context.Propostas.AddAsync(proposta);
    }

    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }

}
