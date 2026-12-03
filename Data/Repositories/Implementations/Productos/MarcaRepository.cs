using Microsoft.EntityFrameworkCore;
using Data.Repositories.Interfaces.Productos;
using Entities.Productos;

namespace Data.Repositories.Implementations.Productos
{
    public class MarcaRepository : IMarcaRepository
    {
        private readonly AppDbContext _context;

        public MarcaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Marca marca)
        {
            ArgumentNullException.ThrowIfNull(marca);

            _context.Marcas.Add(marca);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Marca marca)
        {
            ArgumentNullException.ThrowIfNull(marca);

            var marcaDb = await ObtenerPorIdAsync(marca.MarcaID);

            if (marcaDb is null)
                throw new KeyNotFoundException($"La Marca no existe.");

            marcaDb.Nombre = marca.Nombre;
            marcaDb.ImagenUrl = marca.ImagenUrl;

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
            return await _context.Marcas.AnyAsync(m => m.MarcaID == id);
        }

        public async Task<bool> ExistePorNombreAsync(string nombre)
        {
            return await _context.Marcas.AnyAsync(m => m.Nombre == nombre);
        }

        public async Task<Marca?> ObtenerPorIdAsync(int id)
        {
            return await _context.Marcas.FirstOrDefaultAsync(m => m.MarcaID == id);
        }

        public async Task<Marca?> ObtenerPorNombreAsync(string nombre)
        {
            return await _context.Marcas.FirstOrDefaultAsync(m => m.Nombre == nombre);
        }

        public IQueryable<Marca> ObtenerTodos()
        {
            return _context.Marcas
                .AsNoTracking()
                .AsQueryable();
        }

        private async Task ActualizarEstadoAsync(int id, bool nuevoEstado)
        {
            var marcaParcial = await _context.Marcas.FindAsync(id) ?? throw new KeyNotFoundException("La marca no existe.");
            marcaParcial.Activo = nuevoEstado;


            _context.Entry(marcaParcial).Property(m => m.Activo).IsModified = true;

            await _context.SaveChangesAsync();
        }
    }
}
