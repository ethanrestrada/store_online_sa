using Common.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Business.Shared;
using Common.DTOs;
using Business.Interfaces.Productos;

namespace API.Controllers.Productos
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _service;

        public ProductosController(IProductoService service)
        {
            _service = service;
        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] ProductoPostDTO producto)
        {
            if (producto is null)
                return BadRequest("El Producto no puede ser nulo.");

            if (producto.Inventarios.Count == 0)
                return BadRequest("Al menos un Inventario inicial es requerido.");

            await _service.AgregarAsync(producto);
            return Ok("Producto agregado correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ProductoAlterDTO producto)
        {
            if (producto == null)
                return BadRequest("El Producto no puede ser nulo.");

            if (id <= 0)
                return BadRequest($"El ID del Producto no es válido.");

            await _service.ActualizarAsync(id, producto);
            return Ok($"El Producto ha sido actualizado correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPatch("{id}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Producto no es válido.");

            await _service.ActivarAsync(id);
            return Ok($"El Producto ha sido activado correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPatch("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Producto no es válido.");

            await _service.DesactivarAsync(id);
            return Ok($"El Producto ha sido desactivado correctamente.");

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoGetDTO?>> ObtenerPorId(int id)
        {
            var response = await _service.ObtenerPorIdAsync(id);

            if (response is null)
                return NotFound($"No se encontró el Producto.");

            return Ok(response);

        }

        [AllowAnonymous]
        [HttpGet("{id}/cliente")]
        public async Task<ActionResult<ProductoClienteGetDTO?>> ObtenerPorIdParaCliente(int id)
        {
            var response = await _service.ObtenerPorIdParaClienteAsync(id);

            if (response is null)
                return NotFound($"No se encontró el Producto.");

            return Ok(response);

        }

        [HttpGet("admin")]
        public async Task<ActionResult<PagedResult<ProductoParaUsuarioDTO>>> GetProductosParaUsuarios(
            [FromQuery] string filtro = "todos",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "nombre asc",
            [FromQuery] string? busqueda = null,
            [FromQuery] int? marca = null,
            [FromQuery] int? categoria = null)
        {
            Common.Shared.Pagination.Validate(pageNumber, pageSize);

            var response = await _service.ObtenerRegistrosPaginadosParaUsuariosAsync(
                filtro, pageNumber, pageSize, orderBy, busqueda, marca, categoria);
            return Ok(response);

        }

        [AllowAnonymous]
        [HttpGet("cliente")]
        public async Task<ActionResult<PagedResult<ProductoParaClienteDTO>>> GetProductosParaClientes(
            [FromQuery] int precioMin = 0,
            [FromQuery] int precioMax = 40000,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "nombre asc",
            [FromQuery] string? busqueda = null,
            [FromQuery] List<string>? categorias = null,
            [FromQuery] List<string>? marcas = null)
        {
            Common.Shared.Pagination.Validate(pageNumber, pageSize);

            var response = await _service.ObtenerRegistrosPaginadosParaClientesAsync(
                precioMin, precioMax, pageNumber, pageSize, orderBy, busqueda, categorias, marcas);
            return Ok(response);

        }

        [AllowAnonymous]
        [HttpGet("marcas")]
        public async Task<ActionResult<IEnumerable<MarcaDTO>>> ObtenerMarcas(
            [FromQuery] List<string>? categorias = null,
            [FromQuery] int precioMin = 0,
            [FromQuery] int precioMax = 40000,
            [FromQuery] string? busqueda = null)
        {
            var response = await _service.ObtenerMarcasFiltradasPorProductosAsync(
                categorias, precioMin, precioMax, busqueda);
            return Ok(response);

        }

        [AllowAnonymous]
        [HttpGet("categorias")]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> ObtenerCategorias(
            [FromQuery] List<string>? categorias = null,
            [FromQuery] int precioMin = 0,
            [FromQuery] int precioMax = 40000,
            [FromQuery] string? busqueda = null)
        {
            var response = await _service.ObtenerCategoriasFiltradasPorProductosAsync(
                categorias, precioMin, precioMax, busqueda);
            return Ok(response);

        }

        [HttpGet("buscar")]
        public ActionResult<IEnumerable<BuscarProductoDTO>> BuscarSucursal(
            [FromQuery] string? busqueda = null
            )
        {
            var response = _service.BuscarProductos(busqueda);
            return Ok(response);

        }

        [HttpGet("venta-buscar")]
        public ActionResult<IEnumerable<ProductoConPromocionDTO>> BuscarConPromocion(
            [FromQuery] int sucursalId = 0,
            [FromQuery] string? busqueda = null
            )
        {
            if (sucursalId <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");
            var response = _service.BuscarProductosConPromocion(sucursalId, busqueda);
            return Ok(response);

        }

        [HttpGet("cotizacion-buscar")]
        public ActionResult<IEnumerable<ProductoConPromocionDTO>> BuscarConPromocionCotizacion(
            [FromQuery] int sucursalId = 0,
            [FromQuery] string? busqueda = null
            )
        {
            if (sucursalId <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");
            var response = _service.BuscarProductosConPromocionCotizacion(sucursalId, busqueda);
            return Ok(response);

        }

        [HttpGet("traslado-buscar")]
        public ActionResult<IEnumerable<ProductoConPromocionDTO>> BuscarDisponibles(
            [FromQuery] int sucursalId = 0,
            [FromQuery] string? busqueda = null)
        {
            if (sucursalId <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");
            var response = _service.BuscarProductosConInventario(sucursalId, busqueda);
            return Ok(response);

        }

        [HttpGet("top-vendidos")]
        public async Task<IActionResult> TopVendidos(int? sucursalId)
        {
            var productos = await _service.ObtenerTopProductosMasVendidosAsync(sucursalId);
            return Ok(productos);
        }

        [HttpGet("bajo-stock")]
        public async Task<IActionResult> BajoStock(int? sucursalId)
        {
            var productos = await _service.ObtenerProductosBajoStockAsync(sucursalId);
            return Ok(productos);
        }

        [HttpGet("reporte-mensual")]
        public async Task<IActionResult> ReporteMensual(int? sucursalId = null, int? mes = null, int? anio = null)
        {
            var productos = await _service.ObtenerProductosMasVendidosPorMesAsync(sucursalId, mes, anio);
            return Ok(productos);
        }
    }
}
