using Data.Repositories.Interfaces.Cotizaciones;
using Entities.Cotizaciones;
using Microsoft.EntityFrameworkCore;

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

            var cotizacionDb = await _context.Cotizaciones
                .FirstOrDefaultAsync(c => c.CotizacionID == cotizacion.CotizacionID);

            if (cotizacionDb is null)
                throw new KeyNotFoundException("La Cotización no existe");
        }

        public async Task CambiarEstado(int id, string estado)
        {
            await ActualizarEstadoAsync(id, estado);
        }

        public async Task<Cotizacion?> ObtenerPorIdAsync(int id)
        {
            return await _context.Cotizaciones
                .AsNoTracking()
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

        private async Task ActualizarEstadoAsync(int id, string nuevoEstado)
        {
            var cotizacionParcial = new Cotizacion { CotizacionID = id, Estado = nuevoEstado };

            _context.Cotizaciones.Attach(cotizacionParcial);
            _context.Entry(cotizacionParcial).Property(c => c.Estado).IsModified = true;

            await _context.SaveChangesAsync();
        }
    }
}
