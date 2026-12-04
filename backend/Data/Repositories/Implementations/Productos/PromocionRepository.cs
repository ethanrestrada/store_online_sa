using Data.Repositories.Interfaces.Productos;
using Entities.Productos;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.Implementations.Productos
{
    public class PromocionRepository : IPromocionRepository
    {
        private readonly AppDbContext _context;

        public PromocionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Promocion promocion)
        {
            ArgumentNullException.ThrowIfNull(promocion);

            _context.Promociones.Add(promocion);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Promocion promocion)
        {
            ArgumentNullException.ThrowIfNull(promocion);

            var promocionDb = await _context.Promociones
                .FirstOrDefaultAsync(p => p.PromocionID == promocion.PromocionID);

            if (promocionDb is null)
                throw new KeyNotFoundException("La Promoción no existe.");

            promocionDb.Nombre = promocion.Nombre;
            promocionDb.FechaInicio = promocion.FechaInicio;
            promocionDb.FechaFin = promocion.FechaFin;
            promocionDb.ValorDescuento = promocion.ValorDescuento;
            promocionDb.TipoDescuento = promocion.TipoDescuento;

            await _context.SaveChangesAsync();
        }

        public async Task ActivarAsync(int id)
        {
            await ActualizarEstadoAsync(id, true);
        }

        public async Task ReemplazarProductosAsync(int id, int[] productos)
        {
            var existing = await _context.ProductosPromocion.Where(p => p.PromocionID == id).ToListAsync();
            foreach (var link in existing)
                link.Activo = productos.Contains(link.ProductoID);
            foreach (var productId in productos.Where(key => existing.All(p => p.ProductoID != key)))
                _context.ProductosPromocion.Add(new PromocionProducto { PromocionID = id, ProductoID = productId, Activo = true });
            await _context.SaveChangesAsync();
        }


        public async Task DesactivarAsync(int id)
        {
            await ActualizarEstadoAsync(id, false);
        }

        public async Task<bool> ExistePorIdAsync(int id)
        {
            return await _context.Promociones
                .AnyAsync(p => p.PromocionID == id);
        }

        public async Task<bool> ExisteNombreAsync(string nombre, int? id)
        {
            return await _context.Promociones
                .AnyAsync(p => p.Nombre == nombre && p.PromocionID != id);
        }

        public async Task<Promocion?> ObtenerPorIdAsync(int id)
        {
            return await _context.Promociones
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PromocionID == id);
        }

        public IQueryable<Promocion> ObtenerTodos()
        {
            return _context.Promociones.AsQueryable();
        }

        private async Task ActualizarEstadoAsync(int id, bool nuevoEstado)
        {
            var promocionParcial = new Promocion { PromocionID = id, Activo = nuevoEstado };

            _context.Promociones.Attach(promocionParcial);
            _context.Entry(promocionParcial).Property(p => p.Activo).IsModified = true;

            await _context.SaveChangesAsync();
        }
    }
}