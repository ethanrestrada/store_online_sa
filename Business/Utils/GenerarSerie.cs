namespace Business.Utils
{
    public static class SerieGenerator
    {
        private static readonly object _lock = new object();
        private static int _ultimoNumero = 0;

        public static string GenerarSerieVenta()
        {
            lock (_lock)
            {
                int anio = DateTime.Now.Year;

                _ultimoNumero++;

                string serie = $"VTA-{anio}-{_ultimoNumero:D6}";
                return serie;
            }
        }
    }

}
