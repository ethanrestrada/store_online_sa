using Data.Repositories.Interfaces.Sucursales;
using Entities.Sucursales;
using Microsoft.EntityFrameworkCore;


namespace Data.Repositories.Implementations.Sucursales
{
    public class DetalleTrasladoRepository : IDetalleTrasladoRepository
    {
        private readonly AppDbContext _context;

        public DetalleTrasladoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DetalleTraslado>> ObtenerPorTraslado(int trasladoId)
        {
            return await _context.DetalleTraslados
                .AsNoTracking()
                .Include(dt => dt.Producto)
                .Where(dt => dt.TrasladoID == trasladoId)
                .ToArrayAsync();
        }
    }
}
