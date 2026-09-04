using Business.DTOs;
using Business.Shared;
using Entities.Ventas;

namespace Business.Interfaces.Ventas
{
    public interface IClienteService
    {
        Task<ClienteLoginDTO?> Autenticar(LoginDTO login);
        Task AgregarAsync(ClienteDTO clienteDto);
        Task<(int ClienteID, string Token)> AgregarConTokenAsync(ClienteDTO clienteDto);
        Task ActualizarAsync(int id, ClienteDTO clienteDto);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        IEnumerable<ClienteListadoDTO> BuscarClientes(string? busqueda = null);
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task<PagedResult<ClienteListadoDTO>> ObtenerTodos(
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc", 
            string? busqueda = "");
    }
}
