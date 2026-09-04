using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Business.DTOs;
using Business.Interfaces.Sucursales;
using Business.Shared;

namespace API.Controllers.Sucursales
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrasladosController : ControllerBase
    {
        private readonly ITrasladoService _service;

        public TrasladosController(ITrasladoService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] TrasladoDTO traslado)
        {
            if (traslado is null)
                return BadRequest("El Producto no puede ser nulo.");

            if (traslado.Detalles.Count == 0)
                return BadRequest("Al menos un Producto es requerido para el Traslado.");

            try
            {
                await _service.AgregarAsync(traslado);
                return Ok("Traslado agregado correctamente.");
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
        public async Task<IActionResult> Actualizar(int id, [FromBody] TrasladoPutDTO venta)
        {
            if (venta is null)
                return BadRequest("La Venta no puede ser nulo.");

            if (id <= 0)
                return BadRequest($"El ID de la Venta no es válido.");

            try
            {
                await _service.ActualizarAsync(id, venta);
                return Ok($"El Traslado ha sido actualizado correctamente.");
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

        [HttpPatch("{id}/fecha")]
        public async Task<IActionResult> ActualizarFechaRecepcion(int id, [FromBody] DateTime fechaRecepcion)
        {

            if (id <= 0)
                return BadRequest($"El ID del Traslado no es válido.");

            if (fechaRecepcion == default)
                return BadRequest("La fecha de recepción no es válida.");


            if (fechaRecepcion > DateTime.Now)
                return BadRequest("La fecha de recepción no puede ser una fecha futura.");

            try
            {
                await _service.ActualizarFechaRecepcionAsync(id, fechaRecepcion);
                return Ok($"El Traslado ha sido actualizado correctamente.");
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

        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> Activar(int id, [FromBody] string estado)
        {
            if (id <= 0)
                return BadRequest($"El ID del Traslado no es válido.");

            try
            {
                await _service.ActualizarEstadoAsync(id, estado);
                return Ok($"El estado del Traslado ha sido actualizado correctamente.");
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
        public async Task<ActionResult<TrasladoGetDTO?>> ObtenerPorId(int id)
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

        [HttpGet]
        public async Task<ActionResult<PagedResult<TrasladoGetDTO>>> ObtenerTraslados(
            [FromQuery] int sucursalIDSolicitante,
            [FromQuery] string filtro = "todos",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "nombre asc",
            [FromQuery] string? busqueda = null
            )
        {
            try
            {
                if (pageNumber <= 0) pageNumber = 1;
                if (pageSize <= 0) pageSize = 10;

                var response = await _service.ObtenerTodos(
                    sucursalIDSolicitante, filtro, pageNumber, pageSize, orderBy, busqueda);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpGet("serie")]
        public async Task<ActionResult<string>> ObtenerSerie()
        {
            try
            {
                var response = await _service.GenerarSerieTrasladoAsync();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }
    }
}
