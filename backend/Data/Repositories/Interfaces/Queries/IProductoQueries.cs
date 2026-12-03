using Common.DTOs;
using Common.Shared;
using Common.Utils;
using Entities.Productos;
using Entities.Usuarios;
using Entities.Sucursales;
using Entities.Ventas;
using Data.Repositories.Interfaces.Productos;
using Data.Repositories.Interfaces.Usuarios;
using Data.Repositories.Interfaces.Sucursales;
using Data.Repositories.Interfaces.Ventas;
using Data.Repositories.Interfaces.Queries;

namespace Data.Repositories.Interfaces.Queries;

public interface IProductoQueries
{
    Task<ProductoGetDTO?> ObtenerPorIdAsync(int id);
    Task<ProductoClienteGetDTO?> ObtenerPorIdParaClienteAsync(int id);
    IEnumerable<BuscarProductoDTO> BuscarProductos(string? busqueda = null);
    IEnumerable<ProductoConPromocionDTO> BuscarProductosConPromocion(
            int sucursalID, string? busqueda = null);
    IEnumerable<ProductoConPromocionDTO> BuscarProductosConPromocionCotizacion(
            int sucursalID, string? busqueda = null);
    IEnumerable<ProductoConInventarioDTO> BuscarProductosConInventario(
            int sucursalID, string? busqueda = null);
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
            List<string>? marcas = null
            );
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
