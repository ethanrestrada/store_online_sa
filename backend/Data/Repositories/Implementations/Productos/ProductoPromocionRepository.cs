using Microsoft.EntityFrameworkCore;
using Data.Repositories.Interfaces.Productos;
using Entities.Productos;

namespace Data.Repositories.Implementations.Productos
{
    public class ProductoPromocionRepository : IProductoPromocionRepository
    {
        private readonly AppDbContext _context;

        public ProductoPromocionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(IEnumerable<PromocionProducto> promocionesProductos)
        {
            ArgumentNullException.ThrowIfNull(promocionesProductos);

            await _context.ProductosPromocion.AddRangeAsync(promocionesProductos);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(PromocionProducto promocionProducto)
        {
            _context.ProductosPromocion.Update(promocionProducto);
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
            return await _context.ProductosPromocion.AnyAsync(p => p.PromocionProductoID == id);
        }

        public async Task<IEnumerable<int>> ExistenPorIdsAsync(IEnumerable<int> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            return await _context.ProductosPromocion
                .Where(p => ids.Contains(p.PromocionProductoID))
                .Select(p => p.PromocionProductoID)
                .ToListAsync();
        }

        public async Task<PromocionProducto?> ObtenerPorPromocionYProductoAsync(int promocionId, int productoId)
        {
            return await _context.ProductosPromocion
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.PromocionID == promocionId &&
                    p.ProductoID == productoId);
        }

        public async Task<IEnumerable<PromocionProducto>> ObtenerPorPromocion(int promocionId)
        {
            return await _context.ProductosPromocion
                .Include(p => p.Producto)
                .AsNoTracking()
                .Where(p => p.PromocionID == promocionId && p.Activo == true)
                .ToArrayAsync();
        }

        private async Task ActualizarEstadoAsync(IEnumerable<int> ids, bool nuevoEstado)
        {
            ArgumentNullException.ThrowIfNull(ids);

            var promosParciales = ids.Select(id => new PromocionProducto
            {
                PromocionProductoID = id,
                Activo = nuevoEstado
            });

            foreach (var promo in promosParciales)
            {
                _context.ProductosPromocion.Attach(promo);
                _context.Entry(promo).Property(p => p.Activo).IsModified = true;
            }

            await _context.SaveChangesAsync();
        }
    }
}
