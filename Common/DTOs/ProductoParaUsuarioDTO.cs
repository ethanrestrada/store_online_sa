namespace Common.DTOs
{
    public class ProductoParaUsuarioDTO
    {
        public int ProductoID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
        public string MarcaNombre { get; set; } = string.Empty;
    }

}
