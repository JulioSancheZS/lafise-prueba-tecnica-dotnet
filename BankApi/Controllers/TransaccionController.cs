using BankApi.DTOs.Transaccion;
using BankApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransaccionController : ControllerBase
    {
        private readonly ITransaccionService _transaccionService;

        public TransaccionController(ITransaccionService transaccionService)
        {
            _transaccionService = transaccionService;
        }

        [HttpPost("Deposito")]
        public async Task<IActionResult> Depositar([FromBody] OperacionCuentaDto dto)
        {
            try
            {
                var transaccion = await _transaccionService
                    .DepositarAsync(dto.NumCuenta, dto.Monto);

                return Ok(new
                {
                    transaccion.Id,
                    transaccion.Tipo,
                    transaccion.Monto,
                    transaccion.Fecha,
                    transaccion.SaldoDespues
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("Retiro")]
        public async Task<IActionResult> Retirar([FromBody] OperacionCuentaDto dto)
        {
            try
            {
                var transaccion = await _transaccionService
                    .RetirarAsync(dto.NumCuenta, dto.Monto);

                return Ok(new
                {
                    transaccion.Id,
                    transaccion.Tipo,
                    transaccion.Monto,
                    transaccion.Fecha,
                    transaccion.SaldoDespues
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{numeroCuenta}/resumen")]
        public async Task<IActionResult> ObtenerResumen(string numeroCuenta)
        {
            try
            {
                var resumen = await _transaccionService.ObtenerResumenAsync(numeroCuenta);
                return Ok(resumen);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
