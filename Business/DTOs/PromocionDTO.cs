namespace Business.DTOs
{
    public class PromocionDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string TipoDescuento { get; set; } = string.Empty;
        public decimal ValorDescuento { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }

    public class PromocionPostDTO : PromocionDTO
    {
        public List<PromocionProductoDTO> Productos { get; set; } = [];
    }

    public class PromocionProductoDTO
    {
        public int ProductoID { get; set; }
    }

    public class PromocionPaginadoDTO : PromocionDTO
    {
        public int PromocionID { get; set; }
    }
}
