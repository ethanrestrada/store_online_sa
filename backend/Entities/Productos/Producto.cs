namespace Entities.Productos
{
    public class Producto
    {
        public int ProductoID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal PrecioUnitario
        {
            get; set;
        }
        public string ImagenUrl { get; set; } = string.Empty;
        public bool Activo
        {
            get; set;
        }
        public DateTime CreadoEl
        {
            get; set;
        }
        public int MarcaID
        {
            get; set;
        }
        public int CategoriaProductoID
        {
            get; set;
        }

        // Objetos de navegacion
        public CategoriaProducto Categoria { get; set; } = null!;
        public Marca Marca { get; set; } = null!;
        public List<Inventario> Inventarios { get; set; } = [];
        public List<PromocionProducto> PromocionProductos { get; set; } = [];
    }
}