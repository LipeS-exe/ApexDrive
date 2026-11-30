using ApexDrive.Models;

namespace ApexDrive.Services;

public interface IClienteService
{
    Task<List<Cliente>> ListarAsync();
    Task<Cliente?> ObterPorIdAsync(int id);
    Task<Cliente> CriarAsync(Cliente cliente);
    Task<bool> AtualizarAsync(int id, Cliente clienteAtualizado);
    Task<bool> RemoverAsync(int id);
}
