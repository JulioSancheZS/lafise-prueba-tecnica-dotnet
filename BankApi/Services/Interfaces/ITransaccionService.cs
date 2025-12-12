using BankApi.DTOs.Transaccion;
using BankApi.Models;

namespace BankApi.Services.Interfaces
{
    public interface ITransaccionService
    {
        //Task<Transaccion> CrearTransaccionAsync(CrearTransaccionDto entidad);
        Task<Transaccion> DepositarAsync(string numeroCuenta, decimal monto);
        Task<Transaccion> RetirarAsync(string numeroCuenta, decimal monto);
        Task<ResumenCuentaDto> ObtenerResumenAsync(string numeroCuenta);
    }
}
