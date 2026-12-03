using Common.DTOs;
using Common.Shared;
using Common.Utils;
using Entities.Productos;
using Entities.Usuarios;
using Entities.Sucursales;
using Entities.Ventas;
using Data.Repositories.Interfaces.Productos;
using Data.Repositories.Interfaces.Usuarios;
using Data.Repositories.Interfaces.Sucursales;
using Data.Repositories.Interfaces.Ventas;
using Data.Repositories.Interfaces.Queries;

namespace Data.Repositories.Interfaces.Queries;

public interface ILogQueries
{
    Task<PagedResult<LogDTO>> ObtenerLogsPaginadosAsync(
            int sucursalId = 0,
            string filtro = "recientes",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "fecha asc");
}
