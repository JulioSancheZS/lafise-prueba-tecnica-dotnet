using BankApi.Data;
using BankApi.Models;
using BankApi.Services.Implementacion;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApi.Test
{
    public class OperacionesDepositoRetiroTest
    {
        [Fact]
        public async Task Deposito_DeberiaIncrementarSaldo()
        {
            var options = new DbContextOptionsBuilder<BankDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new BankDbContext(options);

            var cuenta = new CuentaBancaria
            {
                NumeroCuenta = "123456789",
                SaldoActual = 1000,
                ClienteId = 1
            };

            context.Cuentas.Add(cuenta);
            await context.SaveChangesAsync();

            var service = new TransaccionService(context);


            var transaccion = await service.DepositarAsync("123456789", 500);

            Assert.Equal(1500, transaccion.SaldoDespues);
        }

        [Fact]
        public async Task Retiro_DeberiaDisminuirSaldo()
        {
            var options = new DbContextOptionsBuilder<BankDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new BankDbContext(options);

            var cuenta = new CuentaBancaria
            {
                NumeroCuenta = "123456789",
                SaldoActual = 800,
                ClienteId = 1
            };

            context.Cuentas.Add(cuenta);
            await context.SaveChangesAsync();

            var service = new TransaccionService(context);

            var transaccion = await service.RetirarAsync("123456789", 300);

            Assert.Equal(500, transaccion.SaldoDespues);
        }

        [Fact]
        public async Task Retiro_SinFondos_DeberiaFallar()
        {
            var options = new DbContextOptionsBuilder<BankDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new BankDbContext(options);

            var cuenta = new CuentaBancaria
            {
                NumeroCuenta = "555555555",
                SaldoActual = 100,
                ClienteId = 1
            };

            context.Cuentas.Add(cuenta);
            await context.SaveChangesAsync();

            var service = new TransaccionService(context);

            var exception = await Assert.ThrowsAsync<Exception>(async () =>
                await service.RetirarAsync("555555555", 300)
             );

            Assert.Equal("Saldo insuficiente.", exception.Message);
        }
    }
}
