using BankApi.Models;

namespace BankApi.Services.Interfaces
{
    public interface IClienteService
    {
        Task<IEnumerable<Cliente>> GetClientesAsync();
        Task<Cliente> CrearClienteAsync(Cliente cliente);
    }
}
