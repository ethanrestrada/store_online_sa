using Entities.Usuarios;

namespace Data.Repositories.Interfaces.Usuarios
{
    public interface IUsuarioRepository
    {
        Task AgregarAsync(Usuario usuario);
        Task ActualizarAsync(Usuario usuario);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<bool> ExistePorIdAsync(int id);
        Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario, int? excluirId);
        Task<Usuario?> ObtenerPorIdAsync(int id);
        Task<Usuario?> ObtenerPorNombreDeUsuarioAsync(string nombreUsuario);
        IQueryable<Usuario> ObtenerTodos();
        Task<List<Rol>> ObtenerRolesAsync();
        Task RegistrarInicioSesion(int usuarioId, int sucursalId, string nombreUsuario);
    }
}
