namespace Common.DTOs
{
    public class VentaDTO
    {
        public decimal Total
        {
            get; set;
        }
        public DateTime Fecha
        {
            get; set;
        }
    }

    public class VentaPostDTO : VentaDTO
    {
        public int ClienteID
        {
            get; set;
        }
        public int SucursalID
        {
            get; set;
        }
        public int? UsuarioID { get; set; } = null;
        public List<DetalleVentaPostDTO> Detalles { get; set; } = [];
    }

    public class VentaGetDTO
    {
        public int VentaID
        {
            get; set;
        }
        public int SucursalID
        {
            get; set;
        }
        public decimal Total
        {
            get; set;
        }
        public List<DetalleVentaPaginadoDTO> Detalles { get; set; } = [];
        public string Serie { get; set; } = string.Empty;
        public DateTime Fecha
        {
            get; set;
        }
        public string Estado { get; set; } = string.Empty;
        public ClienteListadoDTO Cliente { get; set; } = new();
        public VentaUsuarioDTO? Usuario { get; set; } = null!;
    }

    public class VentaUsuarioDTO
    {
        public int UsuarioID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
    }

    public class VentaPutDTO
    {
        // Null preserves the state-only contract. A supplied list replaces all active lines atomically.
        public List<ProductoCantidadDTO>? Detalles
        {
            get; set;
        }
        public decimal Total
        {
            get; set;
        }
        public int UsuarioID
        {
            get; set;
        }
        public string Estado { get; set; } = string.Empty;
        public int SucursalID
        {
            get; set;
        }
        public string Serie { get; set; } = string.Empty;

    }

    public class VentaPaginadaDTO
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
        public string NombreCliente { get; set; } = string.Empty;
        public decimal Total
        {
            get; set;
        }
        public string Estado { get; set; } = string.Empty;
    }

    public class ProductoVentaDTO
    {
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
        public int ProductoID
        {
            get; set;
        }
    }

    public class DetalleVentaDTO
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
        public int VentaID
        {
            get; set;
        }
        public int? PromocionID
        {
            get; set;
        }
    }

    public class DetalleVentaPostDTO : DetalleVentaDTO
    {
        public int ProductoID
        {
            get; set;
        }
    }

    public class DetalleVentaPaginadoDTO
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
        public VentaProductoDTO Producto { get; set; } = new();
        public VentaPromocionDTO? Promocion { get; set; } = null!;
    }

    public class VentaProductoDTO
    {
        public int ProductoID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
    }

    public class VentaPromocionDTO
    {
        public int PromocionID
        {
            get; set;
        }
        public string TipoDescuento { get; set; } = string.Empty;
        public decimal ValorDescuento
        {
            get; set;
        }
        public decimal PrecioFinal
        {
            get; set;
        }
    }
}