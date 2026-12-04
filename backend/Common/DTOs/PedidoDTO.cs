namespace Common.DTOs;

public sealed class PedidoDesdeCarritoDTO
{
    public Guid SolicitudID
    {
        get; set;
    }
    public int SucursalID
    {
        get; set;
    }
    public List<ProductoCantidadDTO>? DetallesEsperados
    {
        get; set;
    }
}

public sealed class PedidoPostDTO
{
    public Guid SolicitudID
    {
        get; set;
    }
    public int SucursalID
    {
        get; set;
    }
    public List<ProductoCantidadDTO> Detalles { get; set; } = [];
}

public sealed class PedidoGetDTO
{
    public int PedidoID
    {
        get; set;
    }
    public int ClienteID
    {
        get; set;
    }
    public string NombreCliente { get; set; } = "";
    public int SucursalID
    {
        get; set;
    }
    public string NombreSucursal { get; set; } = "";
    public DateTime Fecha
    {
        get; set;
    }
    public string Estado { get; set; } = "";
    public decimal TotalEstimado
    {
        get; set;
    }
    public int? VentaID
    {
        get; set;
    }
    public List<PedidoDetalleDTO> Detalles { get; set; } = [];
}

public sealed class PedidoDetalleDTO
{
    public int ProductoID
    {
        get; set;
    }
    public string NombreProducto { get; set; } = "";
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
}

public sealed record DisponibilidadTiendaDTO(int ProductoID, int Stock, decimal PrecioUnitario);
public sealed record SucursalDisponibilidadDTO(int SucursalID, string SucursalNombre, int Stock);