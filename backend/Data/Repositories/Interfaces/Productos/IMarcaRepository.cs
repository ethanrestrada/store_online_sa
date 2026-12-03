using Entities.Productos;

namespace Data.Repositories.Interfaces.Productos
{
    public interface IMarcaRepository
    {
        Task AgregarAsync(Marca marca);
        Task ActualizarAsync(Marca marca);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<bool> ExistePorNombreAsync(string nombre);
        Task<bool> ExistePorIdAsync(int id);
        Task<Marca?> ObtenerPorIdAsync(int id);
        Task<Marca?> ObtenerPorNombreAsync(string nombre);
        IQueryable<Marca> ObtenerTodos();
    }
}
