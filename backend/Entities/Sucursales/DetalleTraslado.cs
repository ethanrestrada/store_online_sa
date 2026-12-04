using Entities.Productos;

namespace Entities.Sucursales
{
    public class DetalleTraslado
    {
        public int DetalleTrasladoID
        {
            get; set;
        }
        public int Cantidad
        {
            get; set;
        }
        public bool Activo
        {
            get; set;
        }
        public int TrasladoID
        {
            get; set;
        }
        public int ProductoID
        {
            get; set;
        }

        public Producto Producto { get; set; } = null!;
    }
}