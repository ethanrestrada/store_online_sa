using Business.DTOs;
using Business.Interfaces.Productos;
using Business.Shared;
using Entities.Productos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers.Productos
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarcasController : ControllerBase
    {
        private readonly IMarcaService _service;

        public MarcasController(IMarcaService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] MarcaAlterDTO marca)
        {
            if (string.IsNullOrWhiteSpace(marca.Nombre))
                return BadRequest("El nombre de la Marca no puede estar vacío.");
           
            if (string.IsNullOrWhiteSpace(marca.ImagenUrl))
                return BadRequest("La imagen de la Marca no puede estar vacío.");

            try
            {
                await _service.AgregarAsync(marca);
                return Ok("Marca agregada correctamente.");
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
        public async Task<IActionResult> Actualizar(int id, [FromBody] MarcaAlterDTO marca)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Marca no es válido.");

            if (string.IsNullOrWhiteSpace(marca.Nombre))
                return BadRequest("El nuevo nombre de la Marca no puede estar vacío.");
            
            if (string.IsNullOrWhiteSpace(marca.ImagenUrl))
                return BadRequest("La nueva imagen de la Marca no puede estar vacío.");

            try
            {
                await _service.ActualizarAsync(id, marca);
                return Ok($"La Marca ha sido actualizada correctamente.");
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
                return BadRequest($"El ID de la Marca no es válido.");

            try
            {
                await _service.ActivarAsync(id);
                return Ok($"La Marca ha sido activada correctamente.");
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
                return BadRequest($"El ID de la Marca no es válido.");

            try
            {
                await _service.DesactivarAsync(id);
                return Ok($"La Marca ha sido desactivada correctamente.");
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
        public async Task<ActionResult<MarcaGetDTO?>> ObtenerPorId(int id)
        {
            try
            {
                var response = await _service.ObtenerPorIdAsync(id);

                if (response is null)
                    return NotFound($"No se encontró la Marca.");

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
        public ActionResult<IEnumerable<MarcaDTO>> ObtenerTodos()
        {
            try
            {
                var response =  _service.ObtenerTodosAsync();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }
        
        [HttpGet("con-imagen")]
        public ActionResult<IEnumerable<MarcaDTO>> ObtenerTodosConImagen()
        {
            try
            {
                var response =  _service.ObtenerTodosConImagenAsync();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpGet("paginados")]
        public async Task<ActionResult<PagedResult<MarcaPaginadaDTO>>> ObtenerMarcasPaginadas(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "nombre asc",
            [FromQuery] string filtro = "todos",
            [FromQuery] string? busqueda = null)
        {
            try
            {
                if (pageNumber <= 0) pageNumber = 1;
                if (pageSize <= 0) pageSize = 10;

                var response = await _service.ObtenerTodosPaginados(
                    pageNumber, pageSize, orderBy, filtro, busqueda);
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
