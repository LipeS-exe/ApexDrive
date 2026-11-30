using ApexDrive.Models;

namespace ApexDrive.Services;

public interface IPropostaService
{
    Task<List<PropostaVenda>> ListarAsync();
    Task<PropostaVenda?> ObterPorIdAsync(int id);
    Task<PropostaVenda> RegistrarAsync(PropostaVenda proposta);
    Task<bool> AprovarAsync(int id);
}