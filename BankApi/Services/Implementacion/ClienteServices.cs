using BankApi.Data;
using BankApi.Models;
using BankApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Services.Implementacion
{
    public class ClienteServices : IClienteService
    {
        private readonly BankDbContext _context;

        public ClienteServices(BankDbContext context)
        {
            _context = context;
        }

        public async Task<Cliente> CrearClienteAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<IEnumerable<Cliente>> GetClientesAsync()
        {
            return await _context.Clientes.ToListAsync();
        }
    }
}
