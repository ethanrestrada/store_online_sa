namespace Common.DTOs;

public sealed class CotizacionPostDTO
{
    public int? ClienteID
    {
        get; set;
    }
    public int SucursalID
    {
        get; set;
    }
    public List<ProductoCantidadDTO> Detalles { get; set; } = [];
}

public sealed class CotizacionPutDTO
{
    public List<ProductoCantidadDTO> Detalles { get; set; } = [];
}

public sealed class CotizacionDesdeCarritoDTO
{
    public int SucursalID
    {
        get; set;
    }
}

public sealed class CotizacionEstadoDTO
{
    public string Estado { get; set; } = string.Empty;
}

public sealed class CotizacionGetDTO
{
    public int CotizacionID
    {
        get; set;
    }
    public int ClienteID
    {
        get; set;
    }
    public int SucursalID
    {
        get; set;
    }
    public DateTime Fecha
    {
        get; set;
    }
    public string Estado { get; set; } = string.Empty;
    public decimal TotalEstimado
    {
        get; set;
    }
    public List<CotizacionDetalleDTO> Detalles { get; set; } = [];
}

public sealed class CotizacionDetalleDTO
{
    public int ProductoID
    {
        get; set;
    }
    public string NombreProducto { get; set; } = string.Empty;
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
    public bool ExistenciaDisponible
    {
        get; set;
    }
}

public sealed class CotizacionListadoDTO
{
    public string NombreCliente { get; set; } = string.Empty;
    public string NombreSucursal { get; set; } = string.Empty;
    public int CotizacionID
    {
        get; set;
    }
    public int ClienteID
    {
        get; set;
    }
    public int SucursalID
    {
        get; set;
    }
    public DateTime Fecha
    {
        get; set;
    }
    public string Estado { get; set; } = string.Empty;
    public decimal TotalEstimado
    {
        get; set;
    }
}