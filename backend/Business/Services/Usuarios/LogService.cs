using Data.Repositories.Interfaces.Queries;
using Common.Shared;
using Common.DTOs;
using Business.Interfaces.Usuarios;

namespace Business.Services.Usuarios
{
    public class LogService : ILogService
    {
        private readonly ILogQueries _queries;
        private readonly BranchAccess _access;

        public LogService(BranchAccess access, ILogQueries queries)
        {
            _queries = queries;
            _access = access;
        }

        public async Task<PagedResult<LogDTO>> ObtenerLogsPaginadosAsync(
            int sucursalId = 0,
            string filtro = "recientes",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "fecha asc")
        {
            sucursalId = _access.Resolve(sucursalId);
            return await _queries.ObtenerLogsPaginadosAsync(sucursalId, filtro, pageNumber, pageSize, orderBy);
        }
    }
}
