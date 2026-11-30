using System.ComponentModel.DataAnnotations;

namespace ApexDrive.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo Nome é obrigatório.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo CPF é obrigatório.")]
    public string Cpf { get; set; } = string.Empty;

    public string Telefone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // 1:N com PropostaVenda -> um cliente pode ter várias propostas (histórico - RF04)
    public ICollection<PropostaVenda> Propostas { get; set; } = new List<PropostaVenda>();
}
