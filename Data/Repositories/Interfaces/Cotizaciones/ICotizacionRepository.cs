using Entities.Cotizaciones;

namespace Data.Repositories.Interfaces.Cotizaciones
{
    public interface ICotizacionRepository
    {
        Task AgregarAsync(Cotizacion cotizacion);
        Task ActualizarAsync(Cotizacion cotizacion);
        Task CambiarEstado(int id, string estado);
        Task<bool> ExistePorIdAsync(int id);
        Task<Cotizacion?> ObtenerPorIdAsync(int id);
        IQueryable<Cotizacion> ObtenerTodos();
    }
}
