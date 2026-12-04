namespace Entities.Productos
{
    public class Promocion
    {
        public int PromocionID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public string TipoDescuento { get; set; } = string.Empty;
        public decimal ValorDescuento
        {
            get; set;
        }
        public DateTime FechaInicio
        {
            get; set;
        }
        public DateTime FechaFin
        {
            get; set;
        }
        public bool Activo
        {
            get; set;
        }
        public List<PromocionProducto> Productos { get; set; } = [];
    }
}