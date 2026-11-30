using System.ComponentModel.DataAnnotations;

namespace ApexDrive.Models;

public class PropostaVenda
{
    public int Id { get; set; }

    // Cliente: por enquanto só o Id (a ligação vem quando existir a classe Cliente)
    public int ClienteId { get; set; }

    // N:1 com Veiculo -> cada proposta é de um veículo
    public int VeiculoId { get; set; }
    public Veiculo? Veiculo { get; set; }

    public decimal ValorProposta { get; set; }
    public decimal ValorEntrada { get; set; }

    [Range(1, 60, ErrorMessage = "A quantidade de parcelas deve estar entre 1 e 60.")]
    public int QuantidadeParcelas { get; set; }

    // Calculado pela API usando a CalculadoraJurosService
    public decimal ValorParcela { get; set; }

    // "Pendente" ou "Aprovada"
    public string Status { get; set; } = "Pendente";

    public DateTime DataProposta { get; set; }

    // Fica vazio (null) até a proposta ser aprovada
    public DateTime? DataAprovacao { get; set; }
}