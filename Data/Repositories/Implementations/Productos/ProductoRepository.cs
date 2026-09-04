using Microsoft.EntityFrameworkCore;
using Entities.Productos;
using Entities.Ventas;
using Data.Repositories.Interfaces.Productos;

namespace Data.Repositories.Implementations.Productos
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;

        public ProductoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Producto producto)
        {
            ArgumentNullException.ThrowIfNull(producto);

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Producto producto)
        {
            ArgumentNullException.ThrowIfNull(producto);

            var productoDb = await _context.Productos.FirstOrDefaultAsync(p => p.ProductoID == producto.ProductoID);

            if (productoDb is null)
                throw new KeyNotFoundException($"El Producto no existe.");

            productoDb.Nombre = producto.Nombre;
            productoDb.Descripcion = producto.Descripcion;
            productoDb.Sku = producto.Sku;
            productoDb.PrecioUnitario = producto.PrecioUnitario;
            productoDb.ImagenUrl = producto.ImagenUrl;
            productoDb.MarcaID = producto.MarcaID;
            productoDb.CategoriaProductoID = producto.CategoriaProductoID;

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

        public async Task<bool> ExisteSkuAsync(string sku, int? excluirProductoId = null)
        {
            var query = _context.Productos.AsQueryable();

            if (excluirProductoId.HasValue)
                query = query.Where(p => p.ProductoID != excluirProductoId.Value);

            return await query.AnyAsync(p => p.Sku == sku);
        }

        public async Task<bool> ExistePorIdAsync(int id)
        {
            return await _context.Productos.AnyAsync(p => p.ProductoID == id);
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Include(p => p.Marca)
                .FirstOrDefaultAsync(p => p.ProductoID == id);
        }

        public async Task<Producto?> ObtenerPorIdConPromocionesAsync(int id)
        {
            return await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Include(p => p.Marca)
                .Include(p => p.PromocionProductos)
                    .ThenInclude(pp => pp.Promocion)
                .FirstOrDefaultAsync(p => p.ProductoID == id);
        }

        public IQueryable<Producto> ObtenerTodos()
        {
            return _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Marca)
                .AsQueryable();
        }

        public IQueryable<Producto> ObtenerProductosPromocionBase()
        {
            return _context.Productos
                .Include(p => p.Inventarios)
                .Include(p => p.PromocionProductos)
                    .ThenInclude(pp => pp.Promocion)
                .AsQueryable();
        }

        public IQueryable<Producto> ObtenerProductosConInventarioBase(int sucursalID)
        {
            return _context.Productos
                .Include(p => p.Inventarios)
                .Where(p => p.Inventarios.Any(i => i.SucursalID == sucursalID && i.Stock > 0))
                .AsQueryable();
        }

        public async Task<List<(Producto Producto, int CantidadVendida)>> ObtenerTopProductosMasVendidosAsync(int? sucursalId = null, int top = 100)
        {
            var query = _context.DetallesVenta
                .Include(dv => dv.Producto)
                .ThenInclude(p => p.Marca)
                .Include(dv => dv.Producto)
                .ThenInclude(p => p.Categoria)
                .Include(dv => dv.Venta)
                .AsQueryable();

            // Filtrar por sucursal si se especifica
            if (sucursalId.HasValue)
                query = query.Where(dv => dv.Venta.SucursalID == sucursalId.Value);

            // Agrupar y obtener los productos más vendidos
            var resultado = await query
                .GroupBy(dv => dv.Producto)
                .Select(g => new
                {
                    Producto = g.Key,
                    CantidadVendida = g.Sum(x => x.Cantidad)
                })
                .OrderByDescending(x => x.CantidadVendida)
                .Take(top)
                .ToListAsync();

            // Retornar en formato más cómodo
            return resultado.Select(r => (r.Producto, r.CantidadVendida)).ToList();
        }

        public async Task<List<(Producto Producto, int Stock, int SucursalID)>> ObtenerProductosBajoStockAsync(int? sucursalId = null, int limite = 20)
        {
            var query = _context.Inventarios
                .Include(i => i.Producto)
                .ThenInclude(p => p.Marca)
                .Include(i => i.Producto)
                .ThenInclude(p => p.Categoria)
                .AsQueryable();

            // Filtrar por sucursal si se especifica
            if (sucursalId.HasValue)
                query = query.Where(i => i.SucursalID == sucursalId.Value);

            // Solo con stock bajo
            query = query.Where(i => i.Stock < 10 && i.Activo);

            // Tomar los 20 con menor stock
            var resultado = await query
                .OrderBy(i => i.Stock)
                .Take(limite)
                .Select(i => new { i.Producto, i.Stock, i.SucursalID })
                .ToListAsync();

            return resultado.Select(r => (r.Producto, r.Stock, r.SucursalID)).ToList();
        }



        private async Task ActualizarEstadoAsync(int id, bool nuevoEstado)
        {
            var productoParcial = new Producto { ProductoID = id, Activo = nuevoEstado };

            _context.Productos.Attach(productoParcial);
            _context.Entry(productoParcial).Property(p => p.Activo).IsModified = true;

            await _context.SaveChangesAsync();
        }
    }
}