using Microsoft.EntityFrameworkCore;
using Business.DTOs;
using Business.Interfaces.Productos;
using Business.Shared;
using Entities.Productos;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Productos
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromocionesController : ControllerBase
    {
        private readonly IPromocionService _service;

        public PromocionesController(IPromocionService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] PromocionPostDTO promocion)
        {
            if (promocion is null)
                return BadRequest("El Producto no puede ser nulo.");

            if (promocion.Productos.Count == 0)
                return BadRequest("La Promoción debe iniciar con al menos un Producto.");

            try
            {
                await _service.AgregarAsync(promocion);
                return Ok("Promoción agregada correctamente.");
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
        public async Task<IActionResult> Actualizar(int id, [FromBody] PromocionDTO promocion)
        {
            if (promocion == null)
                return BadRequest("La Promoción no puede ser nulo.");

            if (id <= 0)
                return BadRequest($"El ID de la Promoción no es válido.");

            try
            {
                await _service.ActualizarAsync(id, promocion);
                return Ok($"La Promoción ha sido actualizado correctamente.");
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
                return BadRequest($"El ID de la Promoción no es válido.");

            try
            {
                await _service.ActivarAsync(id);
                return Ok($"La Promoción ha sido activada correctamente.");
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
                return BadRequest($"El ID de la Promoción no es válido.");

            try
            {
                await _service.DesactivarAsync(id);
                return Ok($"La Promoción ha sido desactivada correctamente.");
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
        public async Task<ActionResult<Promocion?>> ObtenerPorId(int id)
        {
            try
            {
                var response = await _service.ObtenerPorIdAsync(id);

                if (response is null)
                    return NotFound($"No se encontró la Promoción.");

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

        [HttpGet]
        public async Task<ActionResult<PagedResult<PromocionPaginadoDTO>>> ObtenerTodos(
            [FromQuery] string filtro = "todos",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "nombre asc",
            [FromQuery] string? busqueda = null)
        {
            try
            {
                if (pageNumber <= 0) pageNumber = 1;
                if (pageSize <= 0) pageSize = 10;

                var response = await _service.ObtenerTodos(
                    filtro, pageNumber, pageSize, orderBy, busqueda);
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
    }
}
