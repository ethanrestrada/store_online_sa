namespace Entities.Carrito
{
    public class DetalleCarrito
    {
        public int DetalleCarritoID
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
        public decimal Subtotal
        {
            get; set;
        }
        public int CarritoID
        {
            get; set;
        }
        public int ProductoID
        {
            get; set;
        }
    }
}