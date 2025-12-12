namespace BankApi.DTOs.Transaccion
{
    public class TransaccionResponseDto
    {
        public int Id { get; set; }
        public string Tipo { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public decimal SaldoDespues { get; set; }
    }
}
