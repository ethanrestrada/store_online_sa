using Entities.Usuarios;

namespace Entities.Ventas
{
    public class Venta
    {
        public int VentaID
        {
            get; set;
        }
        public string Serie { get; set; } = string.Empty;
        public DateTime Fecha
        {
            get; set;
        }
        public decimal Total
        {
            get; set;
        }
        public string Estado { get; set; } = string.Empty;
        public int ClienteID
        {
            get; set;
        }
        public int? UsuarioID { get; set; } = null!;
        public int SucursalID
        {
            get; set;
        }

        // Objetos de navegacion
        public Cliente Cliente { get; set; } = null!;
        public Usuario Usuario { get; set; } = null!;
        public List<DetalleVenta> Detalles { get; set; } = [];
    }
}