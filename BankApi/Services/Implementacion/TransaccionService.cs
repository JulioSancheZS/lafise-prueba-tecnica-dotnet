using BankApi.Data;
using BankApi.DTOs.Transaccion;
using BankApi.Models;
using BankApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Services.Implementacion
{
    public class TransaccionService : ITransaccionService
    {
        private readonly BankDbContext _context;

        public TransaccionService(BankDbContext context)
        {
            _context = context;
        }

        public async Task<Transaccion> DepositarAsync(string numeroCuenta, decimal monto)
        {
            if (monto <= 0)
                throw new Exception("El monto debe ser mayor a cero.");

            var cuenta = await _context.Cuentas.FirstOrDefaultAsync(x => x.NumeroCuenta == numeroCuenta);

            if (cuenta == null)
                throw new Exception("Cuenta no encontrada.");

            cuenta.SaldoActual += monto;

            var transaccion = new Transaccion
            {
                CuentaBancariaId = cuenta.Id,
                Tipo = "Deposito",
                Monto = monto,
                Fecha = DateTime.Now,
                SaldoDespues = cuenta.SaldoActual
            };

            _context.Transacciones.Add(transaccion);
            await _context.SaveChangesAsync();

            return transaccion;
        }

        public async Task<Transaccion> RetirarAsync(string numeroCuenta, decimal monto)
        {
            if (monto <= 0)
                throw new Exception("El monto debe ser mayor a cero.");

            var cuenta = await _context.Cuentas.FirstOrDefaultAsync(x => x.NumeroCuenta == numeroCuenta);

            if (cuenta == null)
                throw new Exception("Cuenta no encontrada.");

            if (cuenta.SaldoActual < monto)
                throw new Exception("Fondos insuficientes.");

            cuenta.SaldoActual -= monto;

            var transaccion = new Transaccion
            {
                CuentaBancariaId = cuenta.Id,
                Tipo = "Retiro",
                Monto = monto,
                Fecha = DateTime.Now,
                SaldoDespues = cuenta.SaldoActual
            };

            _context.Transacciones.Add(transaccion);
            await _context.SaveChangesAsync();

            return transaccion;
        }

        public async Task<ResumenCuentaDto> ObtenerResumenAsync(string numeroCuenta)
        {
            var cuenta = await _context.Cuentas.FirstOrDefaultAsync(c => c.NumeroCuenta == numeroCuenta);

            if (cuenta == null)
                throw new Exception("Cuenta no encontrada.");

            var transacciones = await _context.Transacciones
                .Where(t => t.CuentaBancariaId == cuenta.Id)
                .OrderBy(t => t.Fecha)
                .ToListAsync();

            decimal saldoFinal = transacciones.Any()
                ? transacciones.Last().SaldoDespues
                : cuenta.SaldoActual;

            var resumen = new ResumenCuentaDto
            {
                NumeroCuenta = numeroCuenta,
                SaldoFinal = saldoFinal,
                Transacciones = transacciones.Select(t => new TransaccionResponseDto
                {
                    Id = t.Id,
                    Tipo = t.Tipo,
                    Monto = t.Monto,
                    Fecha = t.Fecha,
                    SaldoDespues = t.SaldoDespues
                }).ToList()
            };

            return resumen;
        }

    }
}
