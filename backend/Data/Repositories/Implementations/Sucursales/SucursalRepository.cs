using Microsoft.EntityFrameworkCore;
using Entities.Sucursales;
using Data.Repositories.Interfaces.Sucursales;

namespace Data.Repositories.Implementations.Sucursales
{
    public class SucursalRepository : ISucursalRepository
    {
        private readonly AppDbContext _context;

        public SucursalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Sucursal sucursal)
        {
            ArgumentNullException.ThrowIfNull(sucursal);

            _context.Sucursales.Add(sucursal);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Sucursal sucursal)
        {
            ArgumentNullException.ThrowIfNull(sucursal);

            var sucursalDb = await _context.Sucursales.FirstOrDefaultAsync(s => s.SucursalID == sucursal.SucursalID);

            if (sucursalDb is null)
                throw new KeyNotFoundException($"La Sucursal no existe.");

            sucursalDb.Nombre = sucursal.Nombre;
            sucursalDb.Direccion = sucursal.Direccion;
            sucursalDb.Telefono = sucursal.Telefono;
            sucursalDb.Email = sucursal.Email;
            sucursalDb.ImagenUrl = sucursal.ImagenUrl;

            await _context.SaveChangesAsync();
        }

        public async Task ActivarAsync(int id)
        {
            await ActualizarEstado(id, true);
        }

        public async Task DesactivarAsync(int id)
        {
            await ActualizarEstado(id, false);
        }

        public async Task<bool> ExistePorIdAsync(int id)
        {
            return await _context.Sucursales.AnyAsync(s => s.SucursalID == id);
        }

        public async Task<bool> ExisteNombreAsync(string nombre, int? excluirId)
        {
            var query = _context.Sucursales.AsQueryable();

            if (excluirId.HasValue)
                query = query.Where(s => s.SucursalID != excluirId.Value);

            return await query.AnyAsync(s => s.Nombre == nombre);
        }

        public async Task<Sucursal?> ObtenerPorIdAsync(int id)
        {
            return await _context.Sucursales
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SucursalID == id);
        }

        public IQueryable<Sucursal> ObtenerTodos()
        {
            return _context.Sucursales.AsQueryable();
        }

        private async Task ActualizarEstado(int id, bool nuevoEstado)
        {
            var sucursalParcial = new Sucursal { SucursalID = id, Activo = nuevoEstado };

            _context.Sucursales.Attach(sucursalParcial);
            _context.Entry(sucursalParcial).Property(s => s.Activo).IsModified = true;

            await _context.SaveChangesAsync();            
        }
    }
}
