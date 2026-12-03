using Entities.Usuarios;

namespace Data.Repositories.Interfaces.Usuarios
{
    public interface ILogRepository
    {
        IQueryable<Log> ObtenerTodos();
    }
}
