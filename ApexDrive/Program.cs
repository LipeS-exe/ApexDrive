using System.Text.Json.Serialization;
using ApexDrive.Data;
using ApexDrive.Repositories.Implementations;
using ApexDrive.Repositories.Interfaces;
using ApexDrive.services;
using ApexDrive.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// IgnoreCycles evita loop infinito no JSON (Marca -> Veiculos -> Marca...)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// Injeção de dependência - Veículos (Integrante 3)
builder.Services.AddScoped<IVeiculoRepository, VeiculoRepository>();
builder.Services.AddScoped<IVeiculoService, VeiculoService>();
builder.Services.AddScoped<IMarcaService, MarcaDatabaseService>();

// Injeção de dependência - Clientes (Integrante 4)
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();

// Injeção de dependência - Claculadora de Juros (Integrante 5 - Felipe Moura)
builder.Services.AddTransient<ICalculadoraJurosService, CalculadoraJurosService>();
builder.Services.AddScoped<IPropostaRepository, PropostaRepository>();
builder.Services.AddScoped<IPropostaService, PropostaService>();

// Injeção de dependência -  Opcionais (Integrante 2)
builder.Services.AddScoped<IOpcionalRepository, OpcionalRepository>();
builder.Services.AddScoped<IOpcionaisService, OpcionaisService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Em desenvolvimento, habilita a página do Swagger em /swagger
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();