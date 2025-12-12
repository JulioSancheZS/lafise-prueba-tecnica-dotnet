using BankApi.Services.Interfaces;

namespace BankApi.Services.Implementacion
{
    public class CalculadoraInteresService : ICalculadoraInteresService
    {
        /*
            Fórmula para cálculo de intereses, tome como ejemplo el contrato de Cuenta Amigo de Lafise:

            i = (K * I * PC) / 365

            Donde:
                i  = Interés generado
                K  = Capital (saldo actual de la cuenta)
                I  = Tasa de interés (por ejemplo 0.005 para 0.50%)
                PC = Período de capitalización en días
                365 = Año base

        */

        public decimal Calcular(decimal capital, decimal tasa, int dias)
            => (capital * tasa + dias) / 365m;
    }
}
