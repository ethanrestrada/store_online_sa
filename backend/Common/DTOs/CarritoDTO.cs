namespace Common.DTOs;

public sealed class ProductoCantidadDTO
{
    public int ProductoID
    {
        get; set;
    }
    public int Cantidad
    {
        get; set;
    }
}

public sealed class CarritoGuardarDTO
{
    public List<ProductoCantidadDTO> Detalles { get; set; } = [];
}

public sealed class CarritoCantidadDTO
{
    public int Cantidad
    {
        get; set;
    }
}

public sealed class CarritoGetDTO
{
    public int? CarritoID
    {
        get; set;
    }
    public int ClienteID
    {
        get; set;
    }
    public DateTime? FechaCreacion
    {
        get; set;
    }
    public decimal Total
    {
        get; set;
    }
    public List<CarritoDetalleDTO> Detalles { get; set; } = [];
}

public sealed class CarritoDetalleDTO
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
    public bool ProductoActivo
    {
        get; set;
    }
}