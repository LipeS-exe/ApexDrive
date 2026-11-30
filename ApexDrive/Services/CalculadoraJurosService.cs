namespace ApexDrive.Services
{
    public class CalculadoraJurosService : ICalculadoraJurosService
    {
        private const decimal TaxaMensal = 0.015m;
        private const int MaximoParcelas = 60;

        public decimal CalcularParcela(decimal valorFinanciado, int quantidadeParcelas)
        {
            if (valorFinanciado <= 0)
            {
                throw new RegraDeNegocioException("O valor financiado deve ser maior que zero.");
            }

            if (quantidadeParcelas < 1 || quantidadeParcelas > MaximoParcelas)
            {
                throw new RegraDeNegocioException($"A quantidade de parcelas deve estar entre 1 e {MaximoParcelas}.");
            }

            // fator = ( 1 + taxa) elevado a quantidade de parcelas
            decimal fator = 1m;
            for (int i = 0; i < quantidadeParcelas; i++)
            {
                fator *= (1 + TaxaMensal);
            }

            // Tabela Price: todas as parcelas têm o mesmo valor

            decimal parcela = valorFinanciado * TaxaMensal * fator / (fator - 1);

            // Arredondar para duas casas decimais (centavos)
            return Math.Round(parcela, 2, MidpointRounding.AwayFromZero);
        }
    }
}
