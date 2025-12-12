namespace BankApi.DTOs.CuentaCliente
{
    public class CuentaResponseDto
    {
        public int Id { get; set; }
        public string NumeroCuenta { get; set; }
        public decimal SaldoInicial { get; set; }
        public decimal SaldoActual { get; set; }
        public string NombreCliente { get; set; }   
        public int ClienteId { get; set; }
    }
}
