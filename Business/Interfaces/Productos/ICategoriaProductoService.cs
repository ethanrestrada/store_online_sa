using Entities.Productos;

namespace Business.Interfaces.Productos
{
    public interface ICategoriaProductoService
    {
        Task AgregarAsync(string nombre);
        Task ActualizarAsync(int id, string nuevoNombre);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<IEnumerable<CategoriaProducto>> ObtenerTodosAsync();
    }
}
