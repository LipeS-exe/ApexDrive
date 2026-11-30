using System.ComponentModel.DataAnnotations;

namespace ApexDrive.Models
{
	public class Opcional
	{
		public int Id { get; set; }

		[Required(ErrorMessage = "O título é obrigatório.")]
		public string Nome { get; set; } = string.Empty;
		public string Categoria { get; set; } = string.Empty;

		// N:N com Veiculo (lado do Opcional)
		public ICollection<Veiculo> Veiculos { get; set; } = new List<Veiculo>();
	}
}
