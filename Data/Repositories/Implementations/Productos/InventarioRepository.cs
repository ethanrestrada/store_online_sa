using Microsoft.EntityFrameworkCore;
using Entities.Productos;
using Data.Repositories.Interfaces.Productos;

namespace Data.Repositories.Implementations.Productos
{
    public class InventarioRepository : IInventarioRepository
    {
        private readonly AppDbContext _context;

        public InventarioRepository(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task AgregarAsync(IEnumerable<Inventario> inventarios)
        {
            ArgumentNullException.ThrowIfNull(inventarios);

            await _context.Inventarios.AddRangeAsync(inventarios);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(IEnumerable<Inventario> inventarios)
        {
            var ids = inventarios.Select(i => i.InventarioID).ToList();
            var existentes = await _context.Inventarios
                .Where(i => ids.Contains(i.InventarioID))
                .ToListAsync();

            foreach (var inventario in inventarios)
            {
                var inventarioDb = existentes.FirstOrDefault(i => i.InventarioID == inventario.InventarioID);

                if (inventarioDb is null)
                    throw new KeyNotFoundException($"El Inventario no existe.");

                inventarioDb.Stock = inventario.Stock;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Inventario inventario)
        {
            _context.Inventarios.Update(inventario);
            await _context.SaveChangesAsync();
        }

        public async Task ActivarAsync(int id)
        {
            await ActualizarEstadoAsync(id, true);
        }

        public async Task DesactivarAsync(int id)
        {
            await ActualizarEstadoAsync(id, false);
        }

        public async Task<bool> ExistePorIdAsync(int id)
        {
            return await _context.Inventarios
                .AnyAsync(i => i.InventarioID == id);
        }

        public async Task<bool> ExistePorProductoYSucursalAsync(int productoId, int sucursalId)
        {
            return await _context.Inventarios
                .AnyAsync(i => i.ProductoID == productoId && i.SucursalID == sucursalId);
        }

        public async Task<Inventario?> ObtenerPorIdAsync(int id)
        {
            return await _context.Inventarios
                .FirstOrDefaultAsync(i => i.InventarioID == id);
        }

        public async Task<IEnumerable<Inventario>> ObtenerInventariosPorProducto(int productoId)
        {
            return await _context.Inventarios
                .AsNoTracking()
                .Include(i => i.Sucursal)
                .Where(i => i.ProductoID == productoId)
                .ToArrayAsync();
        }
        
        public IQueryable<Inventario> ObtenerInventariosPorSucursal(int sucursalID)
        {
            return _context.Inventarios
                .Include(i => i.Producto)
                .Where(i => i.SucursalID == sucursalID)
                .AsQueryable();
        }

        public async Task<Inventario?> ObtenerPorProductoYSucursalAsync(int productoId, int sucursalId)
        {
            return await _context.Inventarios
                .FirstOrDefaultAsync(i => i.ProductoID == productoId && i.SucursalID == sucursalId);
        }

        public async Task<IEnumerable<(int ProductoID, int Stock)>> ObtenerStockPorProductosYSucursalAsync(IEnumerable<int> productoIds, int sucursalId)
        {
            ArgumentNullException.ThrowIfNull(productoIds);

            return await _context.Inventarios
                .Where(i => productoIds.Contains(i.ProductoID) && i.SucursalID == sucursalId)
                .Select(i => new ValueTuple<int, int>(i.ProductoID, i.Stock))
                .ToListAsync();
        }

        public IQueryable<Inventario> ObtenerQuery()
        {
            return _context.Inventarios.AsQueryable();
        }

        private async Task ActualizarEstadoAsync(int id, bool nuevoEstado)
        {
            var inventarioParcial = new Inventario { InventarioID = id, Activo = nuevoEstado };

            _context.Inventarios.Attach(inventarioParcial);
            _context.Entry(inventarioParcial).Property(i => i.Activo).IsModified = true;

            await _context.SaveChangesAsync();
        }
    }
}
