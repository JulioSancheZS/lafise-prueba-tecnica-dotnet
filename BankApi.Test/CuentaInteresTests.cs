using BankApi.Models;
using BankApi.Services.Implementacion;
using BankApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApi.Test
{
    public class CuentaInteresTests
    {
        public class CalculadoraInteresFake : ICalculadoraInteresService
        {
            public decimal Calcular(decimal capital, decimal tasa, int dias)
            {
                return (capital * tasa * dias) / 365m;
            }
        }

        [Fact]
        public async Task AplicarInteresAsync()
        {
            var context = TestHelper.GetInMemoryDbContext();

            var cuenta = new CuentaBancaria
            {
                NumeroCuenta = "123456789",
                SaldoActual = 1000m,
                SaldoInicial = 1000m,
                ClienteId = 1
            };

            context.Cuentas.Add(cuenta);
            await context.SaveChangesAsync();

            decimal tasa = 0.75m / 100m; // 0.75%
            int dias = 30;

            decimal interesEsperado = (1000m * tasa * dias) / 365m;

            var calculadora = new CalculadoraInteresFake();
            var cuentaService = new CuentaBancariaService(context, calculadora);

            var interesAplicado = await cuentaService.AplicarInteresAsync("123456789", tasa, dias);

            var cuentaActualizada = await context.Cuentas.FirstAsync(c => c.NumeroCuenta == "123456789");

            Assert.Equal(interesEsperado, interesAplicado, precision: 6);
            Assert.Equal(1000m + interesEsperado, cuentaActualizada.SaldoActual, precision: 6);
        }
    }
}
