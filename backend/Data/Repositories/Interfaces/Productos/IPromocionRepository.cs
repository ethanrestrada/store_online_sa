using Entities.Productos;

namespace Data.Repositories.Interfaces.Productos
{
    public interface IPromocionRepository
    {
        Task AgregarAsync(Promocion promocion);
        Task ActualizarAsync(Promocion promocion);
        Task ReemplazarProductosAsync(int id, int[] productos);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<bool> ExistePorIdAsync(int id);
        Task<bool> ExisteNombreAsync(string nombre, int? id);
        Task<Promocion?> ObtenerPorIdAsync(int id);
        IQueryable<Promocion> ObtenerTodos();
    }
}
