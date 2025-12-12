using BankApi.Services.Implementacion;
using BankApi.Services.Interfaces;

namespace BankApi.Test
{
    public class CreacionCuentaTest
    {
        [Fact]
        public async Task CrearCuenta()
        {
            var context = TestHelper.GetInMemoryDbContext();

            var cliente = new BankApi.Models.Cliente
            {
                Nombre = "Julio S�nchez",
                FechaNacimiento = DateTime.Now.AddYears(-30),
                Sexo = "Masculino",
                Ingresos = 31200
            };

            context.Clientes.Add(cliente);
            var calculadoraFake = new CalculadoraInteresFake();

            var cuentaService = new CuentaBancariaService(context, calculadoraFake);

            var cuenta = new BankApi.Models.CuentaBancaria
            {
                ClienteId = cliente.Id,
                NumeroCuenta = "123456789",
                SaldoActual = 5000,
                SaldoInicial = 5000
            };

            var nuevaCuenta = await cuentaService.CrearCuentaAsync(cuenta);

            Assert.NotNull(nuevaCuenta);
            Assert.NotNull(cuenta);
            Assert.Equal(5000, cuenta.SaldoInicial);
            Assert.Equal(5000, cuenta.SaldoActual);
            Assert.False(string.IsNullOrEmpty(cuenta.NumeroCuenta));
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
