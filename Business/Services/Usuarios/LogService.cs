using Business.DTOs;
using Business.Interfaces.Usuarios;
using Business.Shared;
using Data.Repositories.Interfaces.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace Business.Services.Usuarios
{
    public class LogService : ILogService
    {
        private readonly ILogRepository _repository;

        public LogService(ILogRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<LogDTO>> ObtenerLogsPaginadosAsync(
            int sucursalId = 0,
            string filtro = "recientes", 
            int pageNumber = 1,
            int pageSize = 10, 
            string orderBy = "fecha asc")
        {
            var query = _repository.ObtenerTodos().Where(l => l.SucursalID == sucursalId);

            query = filtro switch
            {
                "hoy" => query.Where(l => l.Fecha.Date == DateTime.UtcNow.Date),
                "ultimos 7 dias" => query.Where(l => l.Fecha >= DateTime.UtcNow.AddDays(-7)),
                "ultimo mes" => query.Where(l => l.Fecha >= DateTime.UtcNow.AddMonths(-1)),

                "venta" => query.Where(l => l.VentaID != null ||
                                            EF.Functions.ILike(l.Accion, "%venta%")),
                "inicio de sesion" => query.Where(l => EF.Functions.ILike(l.Accion, "%inicio de sesión%")),
                "backup" => query.Where(l => EF.Functions.ILike(l.Accion, "%backup%")),

                "recientes" => query.OrderByDescending(l => l.Fecha),
                _ => query.OrderBy(l => l.Fecha)
            };

            query = orderBy.ToLower() switch
            {
                "fecha asc" => query.OrderBy(l => l.Fecha),
                "fecha desc" => query.OrderByDescending(l => l.Fecha),
                "accion asc" => query.OrderBy(l => l.Accion),
                "accion desc" => query.OrderByDescending(l => l.Accion),
                "usuario asc" => query.OrderBy(l => l.Usuario.NombreUsuario),
                "usuario desc" => query.OrderByDescending(l => l.Usuario.NombreUsuario),
                "venta asc" => query.OrderBy(l => l.VentaID),
                "venta desc" => query.OrderByDescending(l => l.VentaID),
                _ => query.OrderByDescending(l => l.Fecha)
            };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var itemsDto = items.Select(l => new LogDTO
            {
                LogID = l.LogID,
                Accion = l.Accion,
                Observacion = l.Observacion,
                Fecha = l.Fecha,
                RealizadoPor = l.Usuario.NombreUsuario,
            });

            return new PagedResult<LogDTO>
            {
                Items = itemsDto,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}
