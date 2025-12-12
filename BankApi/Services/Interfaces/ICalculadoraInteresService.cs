namespace BankApi.Services.Interfaces
{
    public interface ICalculadoraInteresService
    {
        decimal Calcular(decimal capital, decimal tasa, int dias);
    }
}
