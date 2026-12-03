using Common.Shared;
using Common.DTOs;
using Business.Shared;

namespace Business.Interfaces.Productos
{
    public interface IMarcaService
    {
        Task AgregarAsync(MarcaAlterDTO marca);
        Task ActualizarAsync(int id, MarcaAlterDTO marca);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<MarcaGetDTO?> ObtenerPorIdAsync(int id);
        IEnumerable<MarcaDTO> ObtenerTodosAsync();
        IEnumerable<MarcaConImagenDTO> ObtenerTodosConImagenAsync();
        Task<PagedResult<MarcaPaginadaDTO>> ObtenerTodosPaginados(
        int pageNumber = 1,
        int pageSize = 10,
        string orderBy = "nombre asc",
        string filtro = "todos",
        string? busqueda = null);
    }
}
