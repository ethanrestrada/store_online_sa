using Entities.Productos;

namespace Data.Repositories.Interfaces.Productos
{
    public interface IProductoRepository
    {
        Task AgregarAsync(Producto producto);
        Task ActualizarAsync(Producto producto);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<bool> ExisteSkuAsync(string sku, int? excluirProductoId = null);
        Task<bool> ExistePorIdAsync(int id);
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task<Producto?> ObtenerPorIdConPromocionesAsync(int id);
        IQueryable<Producto> ObtenerTodos();
        IQueryable<Producto> ObtenerProductosPromocionBase();
        IQueryable<Producto> ObtenerProductosConInventarioBase(int sucursalID);
        Task<List<(Producto Producto, int Stock, int SucursalID)>> ObtenerProductosBajoStockAsync(int? sucursalId = null, int limite = 20);
        Task<List<(Producto Producto, int CantidadVendida)>> ObtenerTopProductosMasVendidosAsync(int? sucursalId = null, int top = 100);
    }
}
