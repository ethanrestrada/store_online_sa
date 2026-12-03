using Common.Shared;
using Common.DTOs;
using Business.Shared;
using Entities.Usuarios;

namespace Business.Interfaces.Usuarios
{
    public interface IUsuarioService
    {
        Task<UsuarioGetDTO?> Autenticar(LoginDTO usuario);
        Task AgregarAsync(UsuarioPostDTO usuario);
        Task ActualizarAsync(int id, UsuarioAlterDTO usuario);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<UsuarioGetDTO?> ObtenerPorIdAsync(int id);
        Task<List<Rol>> ObtenerRolesAsync();
        Task<PagedResult<UsuarioPaginadoDTO>> ObtenerUsuariosPaginadosAsync(
            int sucursalId = 0,
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null);
    }
}
