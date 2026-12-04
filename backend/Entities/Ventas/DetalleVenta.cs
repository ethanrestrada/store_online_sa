using Entities.Productos;

namespace Entities.Ventas
{
    public class DetalleVenta
    {
        public int DetalleVentaID
        {
            get; set;
        }
        public int Cantidad
        {
            get; set;
        }
        public decimal PrecioUnitario
        {
            get; set;
        }
        public decimal PrecioOriginal
        {
            get; set;
        }
        public decimal Subtotal
        {
            get; set;
        }
        public bool Activo
        {
            get; set;
        }
        public int VentaID
        {
            get; set;
        }
        public int ProductoID
        {
            get; set;
        }
        public int? PromocionID
        {
            get; set;
        }

        // Objetos de navegacion
        public Promocion Promocion { get; set; } = null!;
        public Producto Producto { get; set; } = null!;
        public Venta Venta { get; set; } = null!;
    }
}