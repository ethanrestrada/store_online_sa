using Business.Shared;
using Business.DTOs;

namespace Business.Interfaces.Productos
{
    public interface IInventarioService
    {
        Task AgregarAsync(List<InventarioPostDTO> inventariosDTO);
        Task ActualizarAsync(List<InventarioPutDTO> inventariosDTO);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        Task<IEnumerable<InventarioDTO>> ObtenerInventariosPorProducto(int productoId);
        IEnumerable<InventarioSucursalDTO> ObtenerInventariosPorSucursal(int sucursalId);
        Task<InventarioPutDTO?> ObtenerPorProductoYSucursalAsync(int productoId, int sucursalId);
        Task ReducirStockAsync(int sucursalId, List<(int productoId, int cantidad)> productosVendidos);
        Task AumentarStockAsync(int sucursalId, List<(int productoId, int cantidad)> productosVendidos);
        Task<IEnumerable<InventarioStockDTO>> ObtenerStockPorProductosYSucursalAsync(IEnumerable<int> productoIds, int sucursalId);
    }
}
