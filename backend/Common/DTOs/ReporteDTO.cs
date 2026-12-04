namespace Common.DTOs;

public sealed class ClienteFrecuenteDTO
{
    public int ClienteID
    {
        get; set;
    }
    public string Nombre { get; set; } = "";
    public int Compras
    {
        get; set;
    }
    public decimal TotalComprado
    {
        get; set;
    }
    public DateTime UltimaCompra
    {
        get; set;
    }
}
public sealed class CompraReporteDTO
{
    public int VentaID
    {
        get; set;
    }
    public string Serie { get; set; } = "";
    public DateTime Fecha
    {
        get; set;
    }
    public int ClienteID
    {
        get; set;
    }
    public string Cliente { get; set; } = "";
    public int SucursalID
    {
        get; set;
    }
    public string Sucursal { get; set; } = "";
    public decimal Total
    {
        get; set;
    }
}