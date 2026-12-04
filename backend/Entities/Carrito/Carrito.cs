using Entities.Ventas;

namespace Entities.Carrito
{
    public class Carrito
    {
        public int CarritoID
        {
            get; set;
        }
        public DateTime FechaCreacion
        {
            get; set;
        }
        public decimal Total
        {
            get; set;
        }
        public int ClienteID
        {
            get; set;
        }
        public List<DetalleCarrito> Detalles { get; set; } = [];

        // Objetos de navegacion
        public Cliente Cliente { get; set; } = null!;
    }
}