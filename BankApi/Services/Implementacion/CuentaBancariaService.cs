using BankApi.Data;
using BankApi.Models;
using BankApi.Services.Interfaces;
using BankApi.Utils;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Services.Implementacion
{
    public class CuentaBancariaService : ICuentaBancariaService
    {
        private readonly BankDbContext _context;
        private readonly ICalculadoraInteresService _calculadora;

        public CuentaBancariaService(BankDbContext context, ICalculadoraInteresService calculadora)
        {
            _context = context;
            _calculadora = calculadora;
        }

        public async Task<decimal> AplicarInteresAsync(string numeroCuenta, decimal tasa, int dias)
        {
            var cuenta = await _context.Cuentas
             .FirstOrDefaultAsync(x => x.NumeroCuenta == numeroCuenta);

            if (cuenta == null)
                throw new Exception("Cuenta no encontrada.");

            var interes = _calculadora.Calcular(cuenta.SaldoActual, tasa, dias);

            cuenta.SaldoActual += interes;

            await _context.SaveChangesAsync();

            return interes;
        }

        public async Task<CuentaBancaria> CrearCuentaAsync(CuentaBancaria cuenta)
        {
            string numCuenta;

            do
            {
                numCuenta = GenerarNumCuenta.Generar();
            } while (await _context.Cuentas.AnyAsync(x => x.NumeroCuenta == numCuenta));

            var oCuenta = new CuentaBancaria
            {
                NumeroCuenta = numCuenta,
                SaldoInicial = cuenta.SaldoInicial,
                SaldoActual = cuenta.SaldoInicial,
                ClienteId = cuenta.ClienteId,
            };


            _context.Cuentas.Add(oCuenta);
            await _context.SaveChangesAsync();
            return oCuenta;
        }

        public async Task<CuentaBancaria?> GetCuentaPorNumCuentaAsync(string NumCuenta)
        {
            return await _context.Cuentas
           .Include(c => c.Cliente)
           .FirstOrDefaultAsync(x => x.NumeroCuenta == NumCuenta);
        }

        public async Task<IEnumerable<CuentaBancaria>> GetCuentasAsync()
        {
            return await _context.Cuentas
             .Include(x => x.Cliente)
             .ToListAsync();
        }

        public async Task<bool> NumCuentaExisteAsync(string numeroCuenta)
        {
            return await _context.Cuentas.AnyAsync(x => x.NumeroCuenta == numeroCuenta);
        }
    }
}
