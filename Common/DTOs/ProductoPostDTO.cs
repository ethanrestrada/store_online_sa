namespace Common.DTOs
{
    public class ProductoPostDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;
        public int MarcaID { get; set; }
        public int CategoriaProductoID { get; set; }
        public List<InventarioCreateDTO>? Inventarios { get; set; } = [];
    }

    public class InventarioCreateDTO
    {
        public int SucursalID { get; set; }
        public int Stock { get; set; }
    }
}
