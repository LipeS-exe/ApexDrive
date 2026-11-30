using ApexDrive.Models;

namespace ApexDrive.Repositories.Interfaces;

public interface IClienteRepository
{
    Task<List<Cliente>> ListarAsync();
    Task<Cliente?> ObterPorIdAsync(int id);
    Task<bool> CpfExisteAsync(string cpf, int? idIgnorado);
    Task AdicionarAsync(Cliente cliente);
    void Remover(Cliente cliente);
    Task SalvarAsync();
}
