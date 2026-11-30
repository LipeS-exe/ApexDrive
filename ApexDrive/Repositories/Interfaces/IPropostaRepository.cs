using ApexDrive.Models;

namespace ApexDrive.Repositories.Interfaces;

public interface IPropostaRepository
{
    Task<List<PropostaVenda>> ListarAsync();
    Task<PropostaVenda?> ObterPorIdAsync(int id);
    Task<Veiculo?> ObterVeiculoAsync(int veiculoId);
    Task AdicionarAsync(PropostaVenda proposta);
    Task SalvarAsync();
}