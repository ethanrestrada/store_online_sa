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

        public Task ActualizarAsync(Carrito carrito)
        {
            throw new NotImplementedException();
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
                .FirstOrDefaultAsync(c => c.ClienteID == clienteId);
        }
    }
}
