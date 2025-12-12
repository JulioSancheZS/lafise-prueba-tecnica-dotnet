using BankApi.DTOs.PerfilCliente;
using BankApi.Models;
using BankApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BankApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PerfilClienteController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public PerfilClienteController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClienteResponseDto>>> GetClientes()
        {
            try
            {
                var clientes = await _clienteService.GetClientesAsync();

                var clientesDto = clientes.Select(x => new ClienteResponseDto
                {
                    Id = x.Id,
                    Nombre = x.Nombre,
                    FechaNacimiento = x.FechaNacimiento,
                    Sexo = x.Sexo,
                    Ingresos = x.Ingresos
                });

                return Ok(clientesDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<ClienteResponseDto>> CrearCliente([FromBody] CrearClienteDto clienteDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var cliente = new Cliente
                {
                    Nombre = clienteDto.Nombre,
                    FechaNacimiento = clienteDto.FechaNacimiento,
                    Sexo = clienteDto.Sexo.ToString(),
                    Ingresos = clienteDto.Ingresos
                };

                var nuevoCliente = await _clienteService.CrearClienteAsync(cliente);

                var responseDto = new ClienteResponseDto
                {
                    Id = nuevoCliente.Id,
                    Nombre = nuevoCliente.Nombre,
                    FechaNacimiento = nuevoCliente.FechaNacimiento,
                    Sexo = nuevoCliente.Sexo,
                    Ingresos = nuevoCliente.Ingresos
                };

                return CreatedAtAction(nameof(GetClientes), new { id = responseDto.Id }, responseDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
