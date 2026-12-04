namespace Entities.Sucursales
{
    public class Traslado
    {
        public int TrasladoID
        {
            get; set;
        }
        public string Serie { get; set; } = string.Empty;
        public DateTime FechaSolicitud
        {
            get; set;
        }
        public DateTime? FechaEnvio
        {
            get; set;
        }
        public DateTime? FechaRecepcion
        {
            get; set;
        }
        public string Estado { get; set; } = string.Empty;
        public int SucursalOrigenID
        {
            get; set;
        }
        public int SucursalDestinoID
        {
            get; set;
        }
        public int UsuarioID
        {
            get; set;
        }

        // Objetos de navegacion
        public Sucursal SucursalOrigen { get; set; } = null!;
        public Sucursal SucursalDestino { get; set; } = null!;
        public List<DetalleTraslado> Detalles { get; set; } = [];
    }
}