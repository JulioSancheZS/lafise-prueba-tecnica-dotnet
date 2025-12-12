using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankApi.Models
{
    public class Transaccion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public decimal Monto { get; set; }

        [Required]
        public string Tipo { get; set; } // Deposito | Retiro

        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public decimal SaldoDespues { get; set; }
        [Required]
        public int CuentaBancariaId { get; set; }

        public CuentaBancaria Cuenta { get; set; }
    }
}
