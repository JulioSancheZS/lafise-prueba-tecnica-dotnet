using BankApi.Models;
using BankApi.Services.Implementacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApi.Test
{
    public class HistorialTransaccionTest
    {
        [Fact]
        public async Task ObtenerResumenAsync()
        {
            var context = TestHelper.GetInMemoryDbContext();

            var cliente = new BankApi.Models.Cliente
            {
                Nombre = "Julio Sánchez",
                FechaNacimiento = DateTime.Now.AddYears(-30),
                Sexo = "Masculino",
                Ingresos = 31200
            };

            context.Clientes.Add(cliente);

            var cuenta = new BankApi.Models.CuentaBancaria
            {
                ClienteId = cliente.Id,
                NumeroCuenta = "123456789",
                SaldoActual = 5000,
                SaldoInicial = 5000
            };

            context.Cuentas.Add(cuenta);

            var transacciones = new List<Transaccion>
            {
                new Transaccion
                {
                    CuentaBancariaId = cuenta.Id,
                    Tipo = "Deposito",
                    Monto = 200m,
                    SaldoDespues = 700m,
                    Fecha = DateTime.Now.AddDays(-1)
                },
                new Transaccion
                {
                    CuentaBancariaId = cuenta.Id,
                    Tipo = "Retiro",
                    Monto = 100m,
                    SaldoDespues = 600m,
                    Fecha = DateTime.Now
                }
            };

            context.Transacciones.AddRange(transacciones);
            await context.SaveChangesAsync();


            var cuentaService = new TransaccionService(context);

            var resumen = await cuentaService.ObtenerResumenAsync("123456789");

            Assert.Equal("123456789", resumen.NumeroCuenta);
            Assert.Equal(600m, resumen.SaldoFinal);
            Assert.Equal(2, resumen.Transacciones.Count);

            Assert.Equal("Deposito", resumen.Transacciones[0].Tipo);
            Assert.Equal(200m, resumen.Transacciones[0].Monto);
            Assert.Equal(700m, resumen.Transacciones[0].SaldoDespues);

            Assert.Equal("Retiro", resumen.Transacciones[1].Tipo);
            Assert.Equal(100m, resumen.Transacciones[1].Monto);
            Assert.Equal(600m, resumen.Transacciones[1].SaldoDespues);
        }
    }
}
