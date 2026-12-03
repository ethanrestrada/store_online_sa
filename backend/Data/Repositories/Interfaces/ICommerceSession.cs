using Entities.Productos;
using Entities.Sucursales;
using Entities.Ventas;

namespace Data.Repositories.Interfaces;

public interface ICommerceSession
{
    Task ExecuteAsync(Func<Task> operation);
    Task<Venta?> SaleAsync(int id);
    Task<Traslado?> TransferAsync(int id);
    Task<Producto?> ProductAsync(int id);
    Task<Inventario?> InventoryAsync(int productId, int branchId);
    Task<DetalleVenta?> SaleLineAsync(int id);
    Task<bool> ActiveBranchAsync(int id);
    Task<bool> ActiveCustomerAsync(int id);
    Task AddSaleAsync(Venta sale);
    Task AddTransferAsync(Traslado transfer);
    void AddInventory(Inventario inventory);
    void AddLog(Entities.Usuarios.Log log);
    Task SaveAsync();
}
