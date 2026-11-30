using ApexDrive.Models;
using ApexDrive.Repositories.Interfaces;

namespace ApexDrive.Services;

// Regras de negócio das propostas. O acesso ao banco é pedido ao Repository.
public class PropostaService : IPropostaService
{
    private readonly IPropostaRepository _repository;
    private readonly ICalculadoraJurosService _calculadora;

    public PropostaService(IPropostaRepository repository, ICalculadoraJurosService calculadora)
    {
        _repository = repository;
        _calculadora = calculadora;
    }

    public async Task<List<PropostaVenda>> ListarAsync()
    {
        return await _repository.ListarAsync();
    }

    public async Task<PropostaVenda?> ObterPorIdAsync(int id)
    {
        return await _repository.ObterPorIdAsync(id);
    }

    public async Task<PropostaVenda> RegistrarAsync(PropostaVenda proposta)
    {
        // Por enquanto só confere se o Id foi informado (falta a classe Cliente)
        if (proposta.ClienteId <= 0)
        {
            throw new RegraDeNegocioException("Informe o cliente da proposta.");
        }

        if (proposta.ValorProposta <= 0)
        {
            throw new RegraDeNegocioException("O valor da proposta deve ser maior que zero.");
        }

        if (proposta.ValorEntrada < 0 || proposta.ValorEntrada >= proposta.ValorProposta)
        {
            throw new RegraDeNegocioException("A entrada não pode ser negativa e deve ser menor que o valor da proposta.");
        }

        var veiculo = await _repository.ObterVeiculoAsync(proposta.VeiculoId);

        if (veiculo is null)
        {
            throw new RegraDeNegocioException("Veículo não encontrado.");
        }

        if (veiculo.Status != "Disponivel")
        {
            throw new RegraDeNegocioException("Esse veículo não está disponível.");
        }

        decimal valorFinanciado = proposta.ValorProposta - proposta.ValorEntrada;
        proposta.ValorParcela = _calculadora.CalcularParcela(valorFinanciado, proposta.QuantidadeParcelas);

        // Campos que quem define é a API, mesmo que o cliente envie outra coisa
        proposta.Id = 0;
        proposta.Status = "Pendente";
        proposta.DataProposta = DateTime.UtcNow;
        proposta.DataAprovacao = null;
        proposta.Veiculo = null;   // o veículo vem só pelo VeiculoId

        await _repository.AdicionarAsync(proposta);
        await _repository.SalvarAsync();

        // Busca de novo para devolver a proposta com o veículo preenchido
        var criada = await _repository.ObterPorIdAsync(proposta.Id);
        return criada ?? proposta;
    }

    public async Task<bool> AprovarAsync(int id)
    {
        var proposta = await _repository.ObterPorIdAsync(id);

        if (proposta is null)
        {
            return false;
        }

        if (proposta.Status != "Pendente")
        {
            throw new RegraDeNegocioException("Só é possível aprovar uma proposta pendente.");
        }

        // O carro pode ter sido vendido por outra proposta
        if (proposta.Veiculo is null || proposta.Veiculo.Status != "Disponivel")
        {
            throw new RegraDeNegocioException("Esse veículo não está disponível.");
        }

        proposta.Status = "Aprovada";
        proposta.DataAprovacao = DateTime.UtcNow;

        // Baixa automática no estoque
        proposta.Veiculo.Status = "Vendido";

        // Um único SaveChanges grava a proposta e o veículo juntos
        await _repository.SalvarAsync();
        return true;
    }
}