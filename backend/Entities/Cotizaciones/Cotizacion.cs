using Entities.Sucursales;
using Entities.Ventas;

namespace Entities.Cotizaciones
{
    public class Cotizacion
    {
        public int CotizacionID
        {
            get; set;
        }
        public DateTime Fecha
        {
            get; set;
        }
        public decimal TotalEstimado
        {
            get; set;
        }
        public string Estado { get; set; } = string.Empty;
        public int ClienteID
        {
            get; set;
        }
        public int SucursalID
        {
            get; set;
        }
        public ICollection<DetalleCotizacion> Detalles { get; set; } = new List<DetalleCotizacion>();

        // Objetos de navegacion
        public Cliente Cliente { get; set; } = null!;
        public Sucursal Sucursal { get; set; } = null!;
    }
}