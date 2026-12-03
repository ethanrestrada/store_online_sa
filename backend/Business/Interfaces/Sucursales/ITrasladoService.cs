using Common.Shared;
using Common.DTOs;
using Business.Shared;

namespace Business.Interfaces.Sucursales
{
    public interface ITrasladoService
    {
        Task AgregarAsync(TrasladoDTO traslado);
        Task ActualizarFechaRecepcionAsync(int id, DateTime fechaRecepcion);
        Task ActualizarEstadoAsync(int id, string estado);
        Task<TrasladoGetDTO> ObtenerPorIdAsync(int id);
        Task<string> GenerarSerieTrasladoAsync();
        Task<PagedResult<TrasladoListado>> ObtenerTodos(
            int sucursalIDSolicitante,
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "fechaSolicitud asc",
            string? busqueda = null);
        Task ActualizarAsync(int id, TrasladoPutDTO traslado);
    }
}