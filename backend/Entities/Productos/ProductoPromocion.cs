namespace Entities.Productos
{
    public class PromocionProducto
    {
        public int PromocionProductoID
        {
            get; set;
        }
        public int ProductoID
        {
            get; set;
        }
        public int PromocionID
        {
            get; set;
        }
        public Producto Producto { get; set; } = null!;
        public bool Activo
        {
            get; set;
        }
        public Promocion Promocion { get; set; } = null!;
    }
}