using Common.Shared;
using Common.DTOs;
using Business.Shared;

namespace Business.Interfaces.Usuarios
{
    public interface ILogService
    {
        Task<PagedResult<LogDTO>> ObtenerLogsPaginadosAsync(
            int sucursalId = 0,
            string filtro = "recientes",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "fecha asc");
    }
}
