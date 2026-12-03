using Data.Repositories.Interfaces.Ventas;
using Entities.Usuarios;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.Implementations.Ventas
{
    public class VentaRepository : IVentaRepository
    {
        private readonly AppDbContext _context;

        public VentaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Venta venta)
        {
            ArgumentNullException.ThrowIfNull(venta);

            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Venta venta)
        {
            ArgumentNullException.ThrowIfNull(venta);

            var ventaDb = await _context.Ventas
                .FirstOrDefaultAsync(v => v.VentaID == venta.VentaID);

            if (ventaDb is null)
                throw new KeyNotFoundException("La venta no existe");

            //ventaDb.Fecha = venta.Fecha;
            ventaDb.Total = venta.Total;
            ventaDb.UsuarioID = venta.UsuarioID;
            ventaDb.Estado = venta.Estado;

            await _context.SaveChangesAsync();
        }

        public async Task CambiarEstadoAsync(int id, string estado)
        {
            await ActualizarEstadoAsync(id, estado);
        }

        public async Task<bool> ExistePorIdAsync(int id)
        {
            return await _context.Ventas.AnyAsync(v => v.VentaID == id);
        }

        public async Task<Venta?> ObtenerPorIdAsync(int id)
        {
            return await _context.Ventas
                .AsNoTracking()
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .FirstOrDefaultAsync(v => v.VentaID == id);
        }

        public IQueryable<Venta> ObtenerTodos()
        {
            return _context.Ventas
                .AsNoTracking()
                .AsQueryable();
        }

        public Task<List<Venta>> ObtenerParaCliente(int clienteId)
        {
            return _context.Ventas
                .AsNoTracking()
                .Where(v => v.ClienteID == clienteId)
                .ToListAsync();
        }

        public async Task<int> ContarVentasPorAnioAsync(int anio)
        {
            return await _context.Ventas
                .CountAsync(v => v.Fecha.Year == anio);
        }

        public async Task RegistrarLogVenta(
            string accion, 
            string observacion, 
            int usuarioId, 
            int sucursalId, 
            int ventaId)
        {
            var log = new Log
            {
                Fecha = DateTime.UtcNow,
                Accion = accion,
                Observacion = observacion,
                SucursalID = sucursalId,
                UsuarioID = usuarioId,
                VentaID = ventaId,
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }

        private async Task ActualizarEstadoAsync(int id, string nuevoEstado)
        {
            var ventaParcial = new Venta { VentaID = id, Estado = nuevoEstado };

            _context.Ventas.Attach(ventaParcial);
            _context.Entry(ventaParcial).Property(v => v.Estado).IsModified = true;

            await _context.SaveChangesAsync();
        }
    }
}
