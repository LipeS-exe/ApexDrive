namespace ApexDrive.Services;

public interface ICalculadoraJurosService
{
    decimal CalcularParcela(decimal valorFinanciado, int quantidadeParcelas);
}