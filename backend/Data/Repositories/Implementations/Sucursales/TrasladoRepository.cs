using Data.Repositories.Interfaces.Sucursales;
using Entities.Sucursales;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.Implementations.Sucursales
{
    public class TrasladoRepository : ITrasladoRepository
    {

        private readonly AppDbContext _context;

        public TrasladoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Traslado traslado)
        {
            ArgumentNullException.ThrowIfNull(traslado);

            _context.Traslados.Add(traslado);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Traslado traslado)
        {
            ArgumentNullException.ThrowIfNull(traslado);

            var ventaDb = await _context.Traslados
                .FirstOrDefaultAsync(v => v.TrasladoID == traslado.TrasladoID);

            if (ventaDb is null)
                throw new KeyNotFoundException("La venta no existe");

            ventaDb.FechaRecepcion = traslado.FechaRecepcion;
            ventaDb.Estado = traslado.Estado;

            await _context.SaveChangesAsync();
        }

        public async Task ActualizarFechaRecepcionAsync(int id, DateTime fechaRecepcion)
        {
            await ActualizarFechaRecepcion(id, fechaRecepcion);
        }

        public async Task CambiarEstadoAsync(int id, string estado)
        {
            await ActualizarEstado(id, estado);
        }

        public async Task<bool> ExistePorIdAsync(int id)
        {
            return await _context.Traslados
                .AnyAsync(t => t.TrasladoID == id);
        }

        public async Task<bool> ExisteNumeroSerie(string serie)
        {
            return await _context.Traslados.AnyAsync(t => t.Serie == serie);
        }

        public async Task<int> ContarTrasladosPorAnioAsync(int anio)
        {
            return await _context.Traslados
                .CountAsync(t => t.FechaSolicitud.Year == anio);
        }

        public async Task<Traslado?> ObtenerPorIdAsync(int id)
        {
            return await _context.Traslados
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TrasladoID == id);
        }

        public IQueryable<Traslado> ObtenerTodos()
        {
            return _context.Traslados.AsQueryable();
        }

        private async Task ActualizarEstado(int id, string nuevoEstado)
        {
            var trasladoParcial = new Traslado { TrasladoID = id, Estado = nuevoEstado };

            _context.Traslados.Attach(trasladoParcial);
            _context.Entry(trasladoParcial).Property(t => t.Estado).IsModified = true;

            await _context.SaveChangesAsync();
        }

        private async Task ActualizarFechaRecepcion(int id, DateTime nuevaFechaRecepcion)
        {
            var trasladoParcial = new Traslado { TrasladoID = id, FechaRecepcion = nuevaFechaRecepcion };

            _context.Traslados.Attach(trasladoParcial);
            _context.Entry(trasladoParcial).Property(t => t.FechaRecepcion).IsModified = true;

            await _context.SaveChangesAsync();
        }
    }
}