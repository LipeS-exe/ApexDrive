using ApexDrive.models;
using ApexDrive.Models;
using Microsoft.EntityFrameworkCore;

namespace ApexDrive.Data;

public class AppDbContext : DbContext // DbContext é o ORM
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Opcional> Opcionais => Set<Opcional>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<PropostaVenda> Propostas { get; set; }
    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1:N -> uma Marca tem vários Veículos
        // Restrict: não deixa apagar uma marca que ainda tem carros (RN03)
        modelBuilder.Entity<Veiculo>()
            .HasOne(v => v.Marca)
            .WithMany(m => m.Veiculos)
            .HasForeignKey(v => v.MarcaId)
            .OnDelete(DeleteBehavior.Restrict);

        // N:N -> um Veículo tem vários Opcionais e um Opcional está em vários Veículos
        modelBuilder.Entity<Veiculo>()
            .HasMany(v => v.Opcionais)
            .WithMany(o => o.Veiculos)
            .UsingEntity(j => j.ToTable("VeiculoOpcional"));

        // Placa única também no banco (RN01)
        modelBuilder.Entity<Veiculo>()
            .HasIndex(v => v.Placa)
            .IsUnique();


        // 1:N -> um veiculo pode ter várias propostas, mas uma proposta só pode ser de um veículo
        // Restrict: não deixa apagar um veículo que tem proposta
        modelBuilder.Entity<PropostaVenda> ()
            .HasOne(p => p.Veiculo)
            .WithMany(v => v.Propostas)
            .HasForeignKey(p => p.VeiculoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Valores em Dinheiro, até 18 dígitos, sendo 2 casas decimais (centavos)
        modelBuilder.Entity<PropostaVenda>().Property(p => p.ValorProposta).HasPrecision(18, 2);
        modelBuilder.Entity<PropostaVenda>().Property(p => p.ValorEntrada).HasPrecision(18, 2);
        modelBuilder.Entity<PropostaVenda>().Property(p => p.ValorParcela).HasPrecision(18, 2);

        modelBuilder.Entity<Cliente>()
            .HasIndex(c => c.Cpf)
            .IsUnique();

        modelBuilder.Entity<Cliente>()
            .HasMany(c => c.Propostas)
            .WithOne()
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);





    }
}
