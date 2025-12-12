using BankApi.DTOs.CuentaCliente;
using BankApi.Models;
using BankApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuentaBancariaController : ControllerBase
    {
        private readonly ICuentaBancariaService _cuentaBancariaService;

        public CuentaBancariaController(ICuentaBancariaService cuentaBancariaService)
        {
               _cuentaBancariaService = cuentaBancariaService; 
        }

        [HttpPost]
        public async Task<IActionResult> CrearCuenta([FromBody] CrearCuentaDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var oCuenta = new CuentaBancaria
                {
                    ClienteId = dto.ClienteId,
                    SaldoActual = dto.SaldoInicial,
                    SaldoInicial = dto.SaldoInicial,
                };

                var nuevaCuenta = await _cuentaBancariaService.CrearCuentaAsync(oCuenta);

                var response = new CuentaResponseDto
                {
                    Id = nuevaCuenta.Id,
                    NumeroCuenta = nuevaCuenta.NumeroCuenta,
                    SaldoInicial = nuevaCuenta.SaldoInicial,
                    SaldoActual = nuevaCuenta.SaldoActual,
                    ClienteId = nuevaCuenta.ClienteId
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCuentas()
        {
            try
            {
                var cuentas = await _cuentaBancariaService.GetCuentasAsync();

                var response = cuentas.Select(c => new CuentaResponseDto
                {
                    Id = c.Id,
                    NumeroCuenta = c.NumeroCuenta,
                    SaldoInicial = c.SaldoInicial,
                    SaldoActual = c.SaldoActual,
                    ClienteId = c.ClienteId,
                    NombreCliente = c.Cliente.Nombre,
                });

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            } 
        }

        [HttpGet("{numCuenta}/saldo")]
        public async Task<IActionResult> GetSaldo(string numCuenta)
        {
            try
            {
                var cuenta = await _cuentaBancariaService.GetCuentaPorNumCuentaAsync(numCuenta);

                if (cuenta == null)
                    return NotFound(new { message = "Cuenta no encontrada." });

                return Ok(new
                {
                    cuenta.Id,
                    cuenta.NumeroCuenta,
                    cuenta.SaldoActual
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
           
        }
    }
}
