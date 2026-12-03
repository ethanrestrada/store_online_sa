using Microsoft.EntityFrameworkCore;
using Entities.Productos;
using Data.Repositories.Interfaces.Productos;

namespace Data.Repositories.Implementations.Productos
{
    public class CategoriaProductoRepository : ICategoriaProductoRepository
    {
        private readonly AppDbContext _context;

        public CategoriaProductoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(CategoriaProducto categoria)
        {
            ArgumentNullException.ThrowIfNull(categoria);

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(CategoriaProducto categoria)
        {
            ArgumentNullException.ThrowIfNull(categoria);

            var categoriaDb = await ObtenerPorIdAsync(categoria.CategoriaProductoID);

            if (categoriaDb is null)
                throw new KeyNotFoundException($"La Categoria no existe.");

            categoriaDb.Nombre = categoria.Nombre;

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
            return await _context.Categorias.AnyAsync(c => c.CategoriaProductoID == id);
        }

        public async Task<CategoriaProducto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Categorias.FirstOrDefaultAsync(c => c.CategoriaProductoID == id);
        }

        public async Task<CategoriaProducto?> ObtenerPorNombreAsync(string nombre)
        {
            return await _context.Categorias.FirstOrDefaultAsync(c => c.Nombre == nombre);
        }

        public async Task<IEnumerable<CategoriaProducto>> ObtenerTodosAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        private async Task ActualizarEstadoAsync(int id, bool nuevoEstado)
        {
            var categoriaParcial = await _context.Categorias.FindAsync(id) ?? throw new KeyNotFoundException("La categoría no existe.");
            categoriaParcial.Activo = nuevoEstado;

            _context.Entry(categoriaParcial).Property(c => c.Activo).IsModified = true;

            await _context.SaveChangesAsync();
        }
    }
}
