namespace Common.DTOs
{
    public class ProductoParaClienteDTO
    {
        public int ProductoID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;
        public string NombreMarca { get; set; } = string.Empty;
    }
}
