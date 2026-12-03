using Entities.Sucursales;

namespace Data.Repositories.Interfaces.Sucursales
{
    public interface ITrasladoRepository
    {
        Task AgregarAsync(Traslado traslado);
        Task ActualizarAsync(Traslado traslado);
        Task ActualizarFechaRecepcionAsync(int id, DateTime fechaRecepcion);
        Task CambiarEstadoAsync(int id, string estado);
        Task<bool> ExistePorIdAsync(int id);
        Task<bool> ExisteNumeroSerie(string serie);
        Task<Traslado?> ObtenerPorIdAsync(int id);
        IQueryable<Traslado> ObtenerTodos();
        Task<int> ContarTrasladosPorAnioAsync(int anio);
    }
}
