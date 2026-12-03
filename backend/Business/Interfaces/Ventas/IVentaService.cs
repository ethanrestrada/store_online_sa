using Common.Shared;
using Common.DTOs;
using Business.Shared;
using Entities.Sucursales;
using Entities.Ventas;

namespace Business.Interfaces.Ventas
{
    public interface IVentaService
    {
        Task AgregarAsync(VentaPostDTO ventaDto);
        Task ActualizarAsync(int id, VentaPutDTO ventaDto);
        Task CambiarEstadoAsync(int id, string estado);
        Task<string> GenerarSerieVentaAsync();
        Task<VentaGetDTO?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Venta>> ObtenerParaCliente(int clienteId);
        Task<PagedResult<VentaPaginadaDTO>> ObtenerTodos(
            int sucursalId = 0,
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null);
    }
}
