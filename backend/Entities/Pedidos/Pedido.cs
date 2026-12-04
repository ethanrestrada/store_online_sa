using Entities.Ventas;
using Entities.Sucursales;

namespace Entities.Pedidos;

public sealed class Pedido
{
    public int PedidoID
    {
        get; set;
    }
    public Guid SolicitudID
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
    public string Estado { get; set; } = "PENDIENTE";
    public decimal TotalEstimado
    {
        get; set;
    }
    public int? VentaID
    {
        get; set;
    }
    public Cliente Cliente { get; set; } = null!;
    public Sucursal Sucursal { get; set; } = null!;
    public Venta? Venta
    {
        get; set;
    }
    public List<DetallePedido> Detalles { get; set; } = [];
}

public sealed class DetallePedido
{
    public int DetallePedidoID
    {
        get; set;
    }
    public int PedidoID
    {
        get; set;
    }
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