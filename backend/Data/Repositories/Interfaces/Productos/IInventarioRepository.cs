using Entities.Productos;

namespace Data.Repositories.Interfaces.Productos
{
    public interface IInventarioRepository
    {
        Task AgregarAsync(IEnumerable<Inventario> inventarios);
        Task ActualizarAsync(IEnumerable<Inventario> inventarios);
        Task ActualizarAsync(Inventario inventario);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<bool> ExistePorIdAsync(int id);
        Task<bool> ExistePorProductoYSucursalAsync(int productoId, int sucursalId);
        Task<Inventario?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Inventario>> ObtenerInventariosPorProducto(int productoId);
        IQueryable<Inventario> ObtenerInventariosPorSucursal(int sucursalId);
        IQueryable<Inventario> ObtenerQuery();
        Task<Inventario?> ObtenerPorProductoYSucursalAsync(int productoId, int sucursalId);
        Task<IEnumerable<(int ProductoID, int Stock)>> ObtenerStockPorProductosYSucursalAsync(IEnumerable<int> productoIds, int sucursalId);
    }
}
