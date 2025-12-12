namespace BankApi.DTOs.Transaccion
{
    public class ResumenCuentaDto
    {
        public string NumeroCuenta { get; set; }
        public decimal SaldoFinal { get; set; }
        public List<TransaccionResponseDto> Transacciones { get; set; }
    }
}
