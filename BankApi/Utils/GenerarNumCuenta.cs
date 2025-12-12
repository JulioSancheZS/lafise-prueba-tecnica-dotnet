namespace BankApi.Utils
{
    public class GenerarNumCuenta
    {
        private static readonly Random _random = new Random();
        public static string Generar()
        {
            return _random.Next(100_000_000, 1_000_000_000).ToString();
        }
    }
}
