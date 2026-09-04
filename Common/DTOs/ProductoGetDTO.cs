namespace Common.DTOs
{
    public class ProductoGetDTO
    {
        public int ProductoID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public CategoriaDTO Categoria { get; set; } = null!;
        public MarcaDTO Marca { get; set; } = null!;
        public List<InventarioDTO> Inventarios { get; set; } = [];
    }

    public class CategoriaDTO
    {
        public int CategoriaID { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class MarcaDTO
    {
        public int MarcaID { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

}
