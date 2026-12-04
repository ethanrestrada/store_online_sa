using Entities.Sucursales;

namespace Entities.Productos
{
    public class Inventario
    {
        public int InventarioID
        {
            get; set;
        }
        public int ProductoID
        {
            get; set;
        }
        public int SucursalID
        {
            get; set;
        }
        public int Stock
        {
            get; set;
        }
        public bool Activo
        {
            get; set;
        }

        // Objetos de navegacion
        public Producto Producto { get; set; } = null!;
        public Sucursal Sucursal { get; set; } = null!;
    }
}