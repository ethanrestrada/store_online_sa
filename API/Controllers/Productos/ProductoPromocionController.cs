using Business.DTOs;
using Business.Interfaces.Productos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers.Productos
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoPromocionController : ControllerBase
    {
        private readonly IProductoPromocionService _service;

        public ProductoPromocionController(IProductoPromocionService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] List<ProductoPromocionPostDTO> productos)
        {
            if (productos is null || productos.Count == 0)
                return BadRequest("Ningún producto para agregar");

            try
            {
                await _service.AgregarAsync(productos);
                return Ok("Productos agregados a la Promoción correctamente.");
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

        [HttpPatch("activar")]
        public async Task<IActionResult> Activar([FromBody] IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                return BadRequest("Debe proporcionar al menos un ID válido de Producto de la Promoción.");

            try
            {
                await _service.ActivarAsync(ids);
                return Ok(new { mensaje = "Los Productos de la Promoción fueron activados correctamente." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpPatch("desactivar")]
        public async Task<IActionResult> Desactivar([FromBody] IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                return BadRequest("Debe proporcionar al menos un ID válido de Producto de la Promoción.");

            try
            {
                await _service.DesactivarAsync(ids);
                return Ok(new { mensaje = "Los Productos de la Promoción fueron desactivados correctamente." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }


        [HttpGet("promocion/{promocionId}")]
        public async Task<ActionResult<IEnumerable<ProductoPromocionDTO>>> ObtenerInventariosPorProducto(int promocionId)
        {
            if (promocionId <= 0)
                return BadRequest($"El ID de la Promoción no es válido.");

            try
            {
                var response = await _service.ObtenerProductosPorPromocion(promocionId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }
    }
}
