using ApexDrive.Models;
using ApexDrive.Repositories.Interfaces;

namespace ApexDrive.Services;

// Aqui ficam as regras de negócio. O acesso ao banco é pedido ao Repository.
public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Cliente>> ListarAsync()
    {
        return await _repository.ListarAsync();
    }

    public async Task<Cliente?> ObterPorIdAsync(int id)
    {
        return await _repository.ObterPorIdAsync(id);
    }

    public async Task<Cliente> CriarAsync(Cliente cliente)
    {
        cliente.Cpf = SomenteNumeros(cliente.Cpf);
        await ValidarRegrasAsync(cliente, idIgnorado: null);

        cliente.Id = 0;                                      // quem gera o Id é o banco
        cliente.Propostas = new List<PropostaVenda>();       // propostas são criadas em /api/propostas

        await _repository.AdicionarAsync(cliente);
        await _repository.SalvarAsync();

        return cliente;
    }

    public async Task<bool> AtualizarAsync(int id, Cliente clienteAtualizado)
    {
        var cliente = await _repository.ObterPorIdAsync(id);

        if (cliente is null)
        {
            return false;
        }

        clienteAtualizado.Cpf = SomenteNumeros(clienteAtualizado.Cpf);
        await ValidarRegrasAsync(clienteAtualizado, idIgnorado: id);

        // Copia só os campos que podem mudar (o Id e as propostas ficam como estão)
        cliente.Nome = clienteAtualizado.Nome;
        cliente.Cpf = clienteAtualizado.Cpf;
        cliente.Telefone = clienteAtualizado.Telefone;
        cliente.Email = clienteAtualizado.Email;

        await _repository.SalvarAsync();
        return true;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var cliente = await _repository.ObterPorIdAsync(id);   // já vem com as propostas

        if (cliente is null)
        {
            return false;
        }

        // Cliente que já fez proposta não pode ser excluído
        if (cliente.Propostas.Any())
        {
            throw new RegraDeNegocioException("Não é possível excluir um cliente que possui propostas.");
        }

        _repository.Remover(cliente);
        await _repository.SalvarAsync();
        return true;
    }

    // Deixa o CPF só com números: "123.456.789-09" vira "12345678909"
    private static string SomenteNumeros(string texto)
    {
        return new string(texto.Where(char.IsDigit).ToArray());
    }

    private async Task ValidarRegrasAsync(Cliente cliente, int? idIgnorado)
    {
        // O CPF tem 11 números (não confere os dígitos verificadores)
        if (cliente.Cpf.Length != 11)
        {
            throw new RegraDeNegocioException("O CPF deve ter 11 números.");
        }

        // RN01: não pode haver dois clientes com o mesmo CPF
        if (await _repository.CpfExisteAsync(cliente.Cpf, idIgnorado))
        {
            throw new RegraDeNegocioException("Já existe um cliente com esse CPF.");
        }
    }
}
