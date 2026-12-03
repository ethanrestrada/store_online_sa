using Data.Repositories.Interfaces.Carritos;
using Entities.Carrito;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories.Implementations.Carritos
{
    public class CarritoRepository : ICarritoRepository
    {
        private readonly AppDbContext _context;

        public CarritoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Carrito carrito)
        {
            ArgumentNullException.ThrowIfNull(carrito);

            _context.Carritos.Add(carrito);

            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Carrito carrito)
        {
            ArgumentNullException.ThrowIfNull(carrito);
            
            var stored = await _context.Carritos.Include(c => c.Detalles).SingleOrDefaultAsync(c => c.CarritoID == carrito.CarritoID)
                ?? throw new KeyNotFoundException("El carrito no existe.");
            
            stored.Total = carrito.Total;
            
            _context.RemoveRange(stored.Detalles);
            
            stored.Detalles = carrito.Detalles.Select(d => new DetalleCarrito{ 
                ProductoID = d.ProductoID, 
                Cantidad = d.Cantidad, 
                PrecioUnitario = d.PrecioUnitario, 
                Subtotal = d.Subtotal }).ToList();
            
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistePorCliente(int clienteId)
        {
            return await _context.Carritos
                .AnyAsync(c => c.ClienteID == clienteId);
        }

        public async Task<Carrito?> ObtenerPorCliente(int clienteId)
        {
            return await _context.Carritos
                .AsNoTracking()
                .Include(c => c.Detalles)
                .SingleOrDefaultAsync(c => c.ClienteID == clienteId);
        }
    }
}
