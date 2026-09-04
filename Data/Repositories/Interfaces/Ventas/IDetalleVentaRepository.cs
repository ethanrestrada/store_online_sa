using Entities.Ventas;

namespace Data.Repositories.Interfaces.Ventas
{
    public interface IDetalleVentaRepository
    {
        Task AgregarAsync(IEnumerable<DetalleVenta> detalles);
        Task ActualizarAsync(IEnumerable<DetalleVenta> detalles);
        Task ActualizarAsync(DetalleVenta detalle);
        Task ActivarAsync(IEnumerable<int> ids);
        Task DesactivarAsync(IEnumerable<int> ids);
        Task<bool> ExistePorIdAsync(int id);
        Task<IEnumerable<int>> ExistenPorIdsAsync(IEnumerable<int> ids);
        Task<DetalleVenta?> ObtenerPorProductoYVentaAsync(int ventaId, int productoId);
        Task<IEnumerable<DetalleVenta>> ObtenerPorVenta(int ventaId);
        IQueryable<DetalleVenta> ObtenerQuery();
    }
}
