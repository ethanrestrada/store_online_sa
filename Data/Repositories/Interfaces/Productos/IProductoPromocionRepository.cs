using Entities.Productos;

namespace Data.Repositories.Interfaces.Productos
{
    public interface IProductoPromocionRepository
    {
        Task AgregarAsync(IEnumerable<PromocionProducto> promocionesProductos);
        Task ActualizarAsync(PromocionProducto promocionProducto);
        Task ActivarAsync(IEnumerable<int> ids);
        Task DesactivarAsync(IEnumerable<int> ids);
        Task<bool> ExistePorIdAsync(int id);
        Task<IEnumerable<int>> ExistenPorIdsAsync(IEnumerable<int> ids);
        Task<PromocionProducto?> ObtenerPorPromocionYProductoAsync(int promocionId, int productoId);
        Task<IEnumerable<PromocionProducto>> ObtenerPorPromocion(int promocionId);
    }
}
