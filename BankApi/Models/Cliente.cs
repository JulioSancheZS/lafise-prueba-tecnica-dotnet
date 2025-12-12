using System.ComponentModel.DataAnnotations;

namespace BankApi.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        public string Sexo { get; set; } // Masculino | Femenino

        [Required]
        public decimal Ingresos { get; set; }

        public List<CuentaBancaria> Cuentas { get; set; }
    }
}
