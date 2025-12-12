using BankApi.Services.Implementacion;
using BankApi.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApi.Test
{
    public class ConsultaSaldoTest
    {
        [Fact]
        public async Task GetCuentaPorNumCuentaAsync()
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

            await context.SaveChangesAsync();

            var calculadoraFake = new CalculadoraInteresFake();

            var cuentaService = new CuentaBancariaService(context, calculadoraFake);

            var resultado = await cuentaService.GetCuentaPorNumCuentaAsync("123456789");

            Assert.NotNull(resultado);
            Assert.Equal("123456789", resultado!.NumeroCuenta);
            Assert.Equal(5000, resultado.SaldoActual);
            Assert.Equal(cliente.Id, resultado.ClienteId);
        }

        public class CalculadoraInteresFake : ICalculadoraInteresService
        {

            public decimal Calcular(decimal capital, decimal tasaInteres, int dias)
            {
                // Para esta prueba
                return 0;
            }
        }
    }
}
