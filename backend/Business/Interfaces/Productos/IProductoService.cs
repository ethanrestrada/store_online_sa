using Common.Shared;
using Common.DTOs;
using Business.Shared;
using Entities.Productos;

namespace Business.Interfaces.Productos
{
    public interface IProductoService
    {
        Task AgregarAsync(ProductoPostDTO producto);
        Task ActualizarAsync(int id, ProductoAlterDTO producto);
        Task ActivarAsync(int id);
        Task DesactivarAsync(int id);
        IEnumerable<BuscarProductoDTO> BuscarProductos(string? busqueda = null);
        IEnumerable<ProductoConPromocionDTO> BuscarProductosConPromocion(
            int sucursalID, string? busqueda = null);
        IEnumerable<ProductoConPromocionDTO> BuscarProductosConPromocionCotizacion(
            int sucursalID, string? busqueda = null);
        IEnumerable<ProductoConInventarioDTO> BuscarProductosConInventario(
            int sucursalID, string? busqueda = null);
        Task<ProductoGetDTO?> ObtenerPorIdAsync(int id);
        Task<ProductoClienteGetDTO?> ObtenerPorIdParaClienteAsync(int id);
        Task<PagedResult<ProductoParaUsuarioDTO>> ObtenerRegistrosPaginadosParaUsuariosAsync(
            string filtro = "todos",
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null,
            int? marca = null,
            int? categoria = null);
        Task<PagedResult<ProductoParaClienteDTO>> ObtenerRegistrosPaginadosParaClientesAsync(
            int precioMin = 0,
            int precioMax = 40000,
            int pageNumber = 1,
            int pageSize = 10,
            string orderBy = "nombre asc",
            string? busqueda = null,
            List<string>? categorias = null,
            List<string>? marcas = null);
        Task<IEnumerable<MarcaDTO>> ObtenerMarcasFiltradasPorProductosAsync(
            List<string>? categorias = null,
            int precioMin = 0,
            int precioMax = 40000,
            string? busqueda = null);
        Task<IEnumerable<CategoriaDTO>> ObtenerCategoriasFiltradasPorProductosAsync(
            List<string>? categorias = null,
            int precioMin = 0,
            int precioMax = 40000,
            string? busqueda = null);

        Task<List<ProductoMasVendidoDTO>> ObtenerTopProductosMasVendidosAsync(int? sucursalId = null, int top = 100);
        Task<List<ProductoBajoStockDTO>> ObtenerProductosBajoStockAsync(int? sucursalId = null, int limite = 20);
        Task<List<ProductoVentasMensualesDTO>> ObtenerProductosMasVendidosPorMesAsync(int? sucursalId = null, int? mes = null, int? anio = null);
    }
}
