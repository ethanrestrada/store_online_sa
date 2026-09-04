using Business.DTOs;
using Business.Interfaces.Productos;
using Business.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers.Productos
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventariosController : ControllerBase
    {
        private readonly IInventarioService _service;

        public InventariosController(IInventarioService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] List<InventarioPostDTO> inventarios)
        {
            if (inventarios is null || inventarios.Count == 0)
                return BadRequest("Ningún inventario para agregar");

            try
            {
                await _service.AgregarAsync(inventarios);
                return Ok("Inventarios agregados correctamente.");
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

        [HttpPut]
        public async Task<IActionResult> Actualizar([FromBody] List<InventarioPutDTO> inventarios)
        {
            if (inventarios == null || inventarios.Count == 0)
                return BadRequest("Ningún inventario para actualizar.");

            try
            {
                await _service.ActualizarAsync(inventarios);
                return Ok("Inventarios actualizados correctamente.");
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
                return BadRequest($"El ID del Inventario no es válido.");

            try
            {
                await _service.ActivarAsync(id);
                return Ok($"El Inventario ha sido activado correctamente.");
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
                return BadRequest($"El ID del Inventario no es válido.");

            try
            {
                await _service.DesactivarAsync(id);
                return Ok($"El Inventario ha sido desactivado correctamente.");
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

        [HttpGet("producto/{productoId}")]
        public async Task<ActionResult<IEnumerable<InventarioDTO>>> ObtenerInventariosPorProducto(int productoId)
        {
            if (productoId <= 0)
                return BadRequest($"El ID del Producto no es válido.");

            try
            {
                var response = await _service.ObtenerInventariosPorProducto(productoId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpGet("sucursal/{sucursalId}")]
        public ActionResult<IEnumerable<InventarioSucursalDTO>> ObtenerInventariosPorSucursal(int sucursalId)
        {
            if (sucursalId <= 0)
                return BadRequest($"El ID del Producto no es válido.");

            try
            {
                var response =  _service.ObtenerInventariosPorSucursal(sucursalId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpGet("producto-sucursal/{productoId}/{sucursalId}")]
        public async Task<ActionResult<InventarioPutDTO?>> ObtenerPorProductoYSucursal(int productoId, int sucursalId)
        {
            if (productoId <= 0)
                return BadRequest($"El ID del Producto no es válido.");
            
            if (sucursalId <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");

            try
            {
                var response = await _service.ObtenerPorProductoYSucursalAsync(productoId, sucursalId);
                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }


        [HttpPost("stock-por-sucursal/{sucursalId}")]
        public async Task<IActionResult> ObtenerStockPorSucursal(int sucursalId, [FromBody] IEnumerable<int> productoIds)
        {
            try
            {
                var result = await _service.ObtenerStockPorProductosYSucursalAsync(productoIds, sucursalId);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

    }
}
