using ApexDrive.Repositories.Interfaces;
using ApexDrive.Models;
using Microsoft.EntityFrameworkCore;
using ApexDrive.Data;


namespace ApexDrive.Repositories.Implementations;

	
	public class OpcionalRepository : IOpcionalRepository
	{
		private readonly AppDbContext _context;

		public OpcionalRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task<List<Opcional>> ListarAsync()
		{
			return await _context.Opcionais.ToListAsync();
		}

		public async Task<Opcional?> ObterAsync(int id)
		{
			return await _context.Opcionais.FindAsync(id);
		}

		public async Task<bool> ExisteAsync(string nome, string categoria, int? idIgnorado)
		{
		return await _context.Opcionais.AnyAsync(o =>
			o.Nome == nome &&
			o.Categoria == categoria &&
			(idIgnorado == null || o.Id != idIgnorado));
		}

		public void Adicionar(Opcional opcional)
		{
			_context.Opcionais.AddAsync(opcional);
		}

		public void Remover(Opcional opcional)
		{
			_context.Opcionais.Remove(opcional);
		}

		public async Task SalvarAsync()
		{
		await _context.SaveChangesAsync();
		}
	}
