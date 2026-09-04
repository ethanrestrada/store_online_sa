using Data.Repositories.Interfaces.Ventas;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.Implementations.Ventas
{
    public class DetalleVentaRepository : IDetalleVentaRepository
    {
        private readonly AppDbContext _context;

        public DetalleVentaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(IEnumerable<DetalleVenta> detalles)
        {
            ArgumentNullException.ThrowIfNull(detalles);

            await _context.DetallesVenta.AddRangeAsync(detalles);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(IEnumerable<DetalleVenta> detalles)
        {
            var dvs = detalles.Select(i => i.DetalleVentaID).ToList();
            
            var existentes = await _context.DetallesVenta
                .Where(dv => dvs.Contains(dv.DetalleVentaID))
                .ToListAsync();

            foreach (var detalle in detalles)
            {
                var detalleDb = existentes.FirstOrDefault(i => i.DetalleVentaID == detalle.DetalleVentaID);

                if (detalleDb is null)
                    throw new KeyNotFoundException($"El Detalle de la Venta no existe.");

                detalleDb.Cantidad = detalle.Cantidad;
                detalleDb.PrecioUnitario = detalle.PrecioUnitario;
                detalleDb.Subtotal = detalle.Subtotal;
                detalleDb.PromocionID = detalle.PromocionID ?? null;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(DetalleVenta detalle)
        {
            _context.DetallesVenta.Update(detalle);
            await _context.SaveChangesAsync();
        }

        public async Task ActivarAsync(IEnumerable<int> ids)
        {
            await ActualizarEstadoAsync(ids, true);
        }

        public async Task DesactivarAsync(IEnumerable<int> ids)
        {
            await ActualizarEstadoAsync(ids, false);
        }

        public async Task<bool> ExistePorIdAsync(int id)
        {
            return await _context.DetallesVenta.AnyAsync(dv => dv.DetalleVentaID == id);
        }

        public async Task<IEnumerable<int>> ExistenPorIdsAsync(IEnumerable<int> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            return await _context.DetallesVenta
                .Where(dv => ids.Contains(dv.DetalleVentaID))
                .Select(dv => dv.DetalleVentaID)
                .ToListAsync();
        }

        public async Task<DetalleVenta?> ObtenerPorProductoYVentaAsync(int ventaId, int productoId)
        {
            return await _context.DetallesVenta
                .FirstOrDefaultAsync(
                dv => dv.ProductoID == productoId && dv.VentaID == ventaId);
        }

        public async Task<IEnumerable<DetalleVenta>> ObtenerPorVenta(int ventaId)
        {
            return await _context.DetallesVenta
                .AsNoTracking()
                .Include(dv => dv.Promocion)
                .Include(dv => dv.Producto)
                .Where(dv => dv.VentaID == ventaId && dv.Activo == true)
                .ToArrayAsync();
        }

        public IQueryable<DetalleVenta> ObtenerQuery()
        {
            return _context.DetallesVenta.AsNoTracking();
        }

        private async Task ActualizarEstadoAsync(IEnumerable<int> ids, bool nuevoEstado)
        {
            ArgumentNullException.ThrowIfNull(ids);

            var detallesParciales = ids.Select(id => new DetalleVenta
            {
                DetalleVentaID = id,
                Activo = nuevoEstado
            });

            foreach (var detalle in detallesParciales)
            {
                _context.DetallesVenta.Attach(detalle);
                _context.Entry(detalle).Property(dv => dv.Activo).IsModified = true;
            }

            await _context.SaveChangesAsync();
        }
    }
}
