using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Business.Shared;
using Business.DTOs;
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

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] ProductoPostDTO producto)
        {
            if(producto is null)
                return BadRequest("El Producto no puede ser nulo.");

            if (producto.Inventarios.Count == 0)
                return BadRequest("Al menos un Inventario inicial es requerido.");
           
            try
            {
                await _service.AgregarAsync(producto);
                return Ok("Producto agregado correctamente.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ProductoAlterDTO producto)
        {
            if (producto == null)
                return BadRequest("El Producto no puede ser nulo.");

            if (id <= 0)
                return BadRequest($"El ID del Producto no es válido.");

            try
            {
                await _service.ActualizarAsync(id, producto);
                return Ok($"El Producto ha sido actualizado correctamente.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.Message}");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }

        [HttpPatch("{id}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Producto no es válido.");

            try
            {
                await _service.ActivarAsync(id);
                return Ok($"El Producto ha sido activado correctamente.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.Message}");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }

        [HttpPatch("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Producto no es válido.");

            try
            {
                await _service.DesactivarAsync(id);
                return Ok($"El Producto ha sido desactivado correctamente.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.Message}");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoGetDTO?>> ObtenerPorId(int id)
        {
            try
            {
                var response = await _service.ObtenerPorIdAsync(id);

                if (response is null)
                    return NotFound($"No se encontró el Producto.");

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.Message}");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpGet("{id}/cliente")]
        public async Task<ActionResult<ProductoClienteGetDTO?>> ObtenerPorIdParaCliente(int id)
        {
            try
            {
                var response = await _service.ObtenerPorIdParaClienteAsync(id);

                if (response is null)
                    return NotFound($"No se encontró el Producto.");

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.Message}");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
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
            try
            {
                if (pageNumber <= 0) pageNumber = 1;
                if (pageSize <= 0) pageSize = 10;

                var response = await _service.ObtenerRegistrosPaginadosParaUsuariosAsync(
                    filtro, pageNumber, pageSize, orderBy, busqueda, marca, categoria);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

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
            try
            {
                if (pageNumber <= 0) pageNumber = 1;
                if (pageSize <= 0) pageSize = 10;

                var response = await _service.ObtenerRegistrosPaginadosParaClientesAsync(
                    precioMin, precioMax, pageNumber, pageSize, orderBy, busqueda, categorias, marcas);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpGet("marcas")]
        public async Task<ActionResult<IEnumerable<MarcaDTO>>> ObtenerMarcas(
            [FromQuery] List<string>? categorias = null,
            [FromQuery] int precioMin = 0,
            [FromQuery] int precioMax = 40000,
            [FromQuery] string? busqueda = null)
        {
            try
            {
                var response = await _service.ObtenerMarcasFiltradasPorProductosAsync(
                    categorias, precioMin, precioMax, busqueda);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpGet("categorias")]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> ObtenerCategorias(
            [FromQuery] List<string>? categorias = null,
            [FromQuery] int precioMin = 0,
            [FromQuery] int precioMax = 40000,
            [FromQuery] string? busqueda = null)
        {
            try
            {
                var response = await _service.ObtenerCategoriasFiltradasPorProductosAsync(
                    categorias, precioMin, precioMax, busqueda);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpGet("buscar")]
        public ActionResult<IEnumerable<BuscarProductoDTO>> BuscarSucursal(
            [FromQuery] string? busqueda = null
            )
        {
            try
            {
                var response =  _service.BuscarProductos(busqueda);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }
        
        [HttpGet("venta-buscar")]
        public ActionResult<IEnumerable<ProductoConPromocionDTO>> BuscarConPromocion(
            [FromQuery] int sucursalId = 0,
            [FromQuery] string? busqueda = null
            )
        {
            if (sucursalId <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");
            try
            {
                var response =  _service.BuscarProductosConPromocion(sucursalId, busqueda);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }
        
        [HttpGet("cotizacion-buscar")]
        public ActionResult<IEnumerable<ProductoConPromocionDTO>> BuscarConPromocionCotizacion(
            [FromQuery] int sucursalId = 0,
            [FromQuery] string? busqueda = null
            )
        {
            if (sucursalId <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");
            try
            {
                var response =  _service.BuscarProductosConPromocionCotizacion(sucursalId, busqueda);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }
        
        [HttpGet("traslado-buscar")]
        public ActionResult<IEnumerable<ProductoConPromocionDTO>> BuscarDisponibles(
            [FromQuery] int sucursalId = 0,
            [FromQuery] string? busqueda = null)
        {
            if (sucursalId <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");
            try
            {
                var response =  _service.BuscarProductosConInventario(sucursalId, busqueda);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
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
        public async Task<IActionResult> ReporteMensual(int? sucursalId = null, int? mes = null)
        {
            var productos = await _service.ObtenerProductosMasVendidosPorMesAsync(sucursalId, mes);
            return Ok(productos);
        }
    }
}
