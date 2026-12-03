using Common.Shared;
using Common.DTOs;
using Business.Shared;
using Entities.Sucursales;

namespace Business.Interfaces.Sucursales
{
    public interface ISucursalService
    {
        Task AgregarAsync(SucursalDTO sucursal);
        Task ActualizarAsync(int id, SucursalDTO sucursal);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<Sucursal?> ObtenerPorIdAsync(int id);
        Task<PagedResult<SucursalListadoDTO>> ObtenerSucursalesAsync(
        string filtro = "todos",
        int pageNumber = 1,
        int pageSize = 10,
        string? busqueda = null,
        string orderBy = "nombre asc");
        Task<List<SucursalBusquedaDTO>> BuscarSucursal(string? busqueda = null);
    }
}
