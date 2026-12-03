using Microsoft.EntityFrameworkCore;
using Data.Repositories.Interfaces.Usuarios;
using Entities.Usuarios;

namespace Data.Repositories.Implementations.Usuarios
{
    public class LogRepository : ILogRepository
    {
        private readonly AppDbContext _context;

        public LogRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<Log> ObtenerTodos()
        {
            return _context.Logs
                .Include(l => l.Venta)
                .Include(l => l.Usuario)
                .AsNoTracking()
                .AsQueryable();
        }
    }
}
