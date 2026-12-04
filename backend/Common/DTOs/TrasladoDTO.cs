namespace Common.DTOs
{
    public class TrasladoDTO
    {
        public DateTime FechaSolicitud
        {
            get; set;
        }
        public DateTime? FechaEnvio { get; set; } = null!;
        public DateTime? FechaRecepcion { get; set; } = null!;
        public string Serie { get; set; } = string.Empty;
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
        public List<TrasladoDetalleDTO> Detalles { get; set; } = [];
    }

    public class TrasladoListado
    {
        public int TrasladoID
        {
            get; set;
        }
        public DateTime FechaSolicitud
        {
            get; set;
        }
        public string NombreSucursalOrigen { get; set; } = string.Empty;
        public string NombreSucursalDestino { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Serie { get; set; } = string.Empty;
    }

    public class TrasladoGetDTO : TrasladoDTO
    {
        public int TrasladoID
        {
            get; set;
        }
        public string Estado { get; set; } = string.Empty;
    }

    public class TrasladoDetalleDTO
    {
        public int Cantidad
        {
            get; set;
        }
        public int ProductoID
        {
            get; set;
        }
    }

    public class TrasladoPutDTO
    {
        public string Estado { get; set; } = string.Empty;
        public DateTime? FechaRecepcion { get; set; } = null!;
        public DateTime? FechaEnvio { get; set; } = null!;
        public int SucursalID
        {
            get; set;
        }
    }

    public class TrasladoDetalleGetDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public int TrasladoID
        {
            get; set;
        }
        public int Cantidad
        {
            get; set;
        }
        public string NombreProducto { get; set; } = string.Empty;
    }
}