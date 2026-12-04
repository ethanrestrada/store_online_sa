namespace Common.DTOs
{
    public class LogDTO
    {
        public int LogID
        {
            get; set;
        }
        public DateTime Fecha
        {
            get; set;
        }
        public string Accion { get; set; } = string.Empty;
        public string Observacion { get; set; } = string.Empty;
        public string RealizadoPor { get; set; } = string.Empty;
    }
}