using Entities.Productos;

namespace Data.Repositories.Interfaces.Productos
{
    public interface ICategoriaProductoRepository
    {
        Task AgregarAsync(CategoriaProducto categoria);
        Task ActualizarAsync(CategoriaProducto categoria);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<bool> ExistePorIdAsync(int id);
        Task<CategoriaProducto?> ObtenerPorIdAsync(int id);
        Task<CategoriaProducto?> ObtenerPorNombreAsync(string nombre);
        Task<IEnumerable<CategoriaProducto>> ObtenerTodosAsync();
    }
}
