using System.ComponentModel.DataAnnotations;

namespace BankApi.DTOs.PerfilCliente
{
    public class CrearClienteDto
    {
        [Required]
        public string Nombre { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        public string Sexo { get; set; }

        [Required]
        public decimal Ingresos { get; set; }
    }
}
