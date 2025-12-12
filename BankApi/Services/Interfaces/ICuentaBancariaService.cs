using BankApi.Models;

namespace BankApi.Services.Interfaces
{
    public interface ICuentaBancariaService
    {
        Task<CuentaBancaria> CrearCuentaAsync(CuentaBancaria cuenta);
        Task<IEnumerable<CuentaBancaria>> GetCuentasAsync();
        Task<CuentaBancaria?> GetCuentaPorNumCuentaAsync(string NumCuenta);
        Task<bool> NumCuentaExisteAsync(string numeroCuenta);
        Task<decimal> AplicarInteresAsync(string numeroCuenta, decimal tasa, int dias);

    }
}
