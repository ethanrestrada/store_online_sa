using Entities.Ventas;

namespace Data.Repositories.Interfaces.Ventas
{
    public interface IClienteRepository
    {
        Task AgregarAsync(Cliente cliente);
        Task ActualizarAsync(Cliente cliente);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<bool> ExistePorIdAsync(int id);
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task<Cliente?> ObtenerPorNombreDeUsuarioAsync(string nombreUsuario);
        IQueryable<Cliente> ObtenerTodos();
    }
}
