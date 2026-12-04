using Data.Repositories.Interfaces.Cotizaciones;
using Entities.Cotizaciones;
using Microsoft.EntityFrameworkCore;
using Common.DTOs;
using Common.Shared;

namespace Data.Repositories.Implementations.Cotizaciones
{
    public class CotizacionRepository : ICotizacionRepository
    {
        private readonly AppDbContext _context;

        public CotizacionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Cotizacion cotizacion)
        {
            ArgumentNullException.ThrowIfNull(cotizacion);

            _context.Cotizaciones.Add(cotizacion);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Cotizacion cotizacion)
        {
            ArgumentNullException.ThrowIfNull(cotizacion);

            var cotizacionDb = await _context.Cotizaciones.Include(c => c.Detalles)
                .FirstOrDefaultAsync(c => c.CotizacionID == cotizacion.CotizacionID);

            if (cotizacionDb is null)
                throw new KeyNotFoundException("La Cotización no existe");

            cotizacionDb.Fecha = cotizacion.Fecha;
            cotizacionDb.TotalEstimado = cotizacion.TotalEstimado;
            cotizacionDb.Estado = cotizacion.Estado;

            _context.RemoveRange(cotizacionDb.Detalles);

            cotizacionDb.Detalles = cotizacion.Detalles.Select(d => new Entities.Cotizaciones.DetalleCotizacion
            {
                ProductoID = d.ProductoID,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario,
                Subtotal = d.Subtotal,
                ExistenciaDisponible = d.ExistenciaDisponible
            }).ToList();

            await _context.SaveChangesAsync();
        }

        public async Task CambiarEstado(int id, string estado)
        {
            await ActualizarEstadoAsync(id, estado);
        }

        public async Task<Cotizacion?> ObtenerPorIdAsync(int id)
        {
            return await _context.Cotizaciones
                .AsNoTracking()
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(c => c.CotizacionID == id);
        }

        public async Task<bool> ExistePorIdAsync(int id)
        {
            return await _context.Cotizaciones
                .AnyAsync(c => c.CotizacionID == id);
        }

        public IQueryable<Cotizacion> ObtenerTodos()
        {
            return _context.Cotizaciones.AsQueryable();
        }

        public async Task<PagedResult<CotizacionListadoDTO>> ObtenerPaginadasAsync(int? clienteId, int? sucursalId,
            string? estado, int pageNumber, int pageSize, DocumentoFiltrosDTO? filtros = null)
        {
            Pagination.Validate(pageNumber, pageSize);
            var query = _context.Cotizaciones.AsNoTracking();
            if (clienteId.HasValue)
                query = query.Where(c => c.ClienteID == clienteId.Value);
            if (sucursalId.HasValue)
                query = query.Where(c => c.SucursalID == sucursalId.Value);
            if (estado is not null)
                query = query.Where(c => c.Estado == estado);
            if (!string.IsNullOrWhiteSpace(filtros?.Busqueda))
            {
                var term = filtros.Busqueda.Trim().ToLowerInvariant();
                var id = int.TryParse(term.TrimStart('#'), out var number) ? number : 0;
                query = query.Where(c => c.CotizacionID == id || c.Cliente.Nombre.ToLower().Contains(term));
            }
            if (filtros?.DesdeUtc is { } desde)
                query = query.Where(c => c.Fecha >= desde);
            if (filtros?.HastaUtcExclusiva is { } hasta)
                query = query.Where(c => c.Fecha < hasta);
            var total = await query.CountAsync();
            var items = await query.OrderByDescending(c => c.Fecha).ThenByDescending(c => c.CotizacionID)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .Select(c => new CotizacionListadoDTO
                {
                    CotizacionID = c.CotizacionID,
                    ClienteID = c.ClienteID,
                    SucursalID = c.SucursalID,
                    Fecha = c.Fecha,
                    Estado = c.Estado,
                    TotalEstimado = c.TotalEstimado,
                    NombreCliente = c.Cliente.Nombre,
                    NombreSucursal = c.Sucursal.Nombre
                }).ToArrayAsync();
            return new PagedResult<CotizacionListadoDTO>
            {
                Items = items,
                TotalCount = total,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        private async Task ActualizarEstadoAsync(int id, string nuevoEstado)
        {
            var cotizacionParcial = new Cotizacion { CotizacionID = id, Estado = nuevoEstado };

            _context.Cotizaciones.Attach(cotizacionParcial);
            _context.Entry(cotizacionParcial).Property(c => c.Estado).IsModified = true;

            await _context.SaveChangesAsync();
        }
    }
}