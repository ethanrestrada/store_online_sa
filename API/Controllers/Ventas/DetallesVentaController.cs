using Business.DTOs;
using Business.Interfaces.Ventas;
using Business.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers.Ventas
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetallesVentaController : ControllerBase
    {
        private readonly IDetalleVentaService _service;

        public DetallesVentaController(IDetalleVentaService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] List<DetalleVentaPostDTO> detalles)
        {
            if (detalles is null || detalles.Count == 0)
                return BadRequest("Ningún detalle para agregar");

            try
            {
                await _service.AgregarAsync(detalles);
                return Ok("Detalles agregados correctamente.");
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
        public async Task<IActionResult> Actualizar([FromBody] List<DetalleVentaDTO> detalles)
        {
            if (detalles == null || detalles.Count == 0)
                return BadRequest("Ningún detalle para actualizar.");

            try
            {
                await _service.ActualizarAsync(detalles);
                return Ok("Detalles actualizados correctamente.");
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

        [HttpPatch("activar")]
        public async Task<IActionResult> Activar([FromBody] IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                return BadRequest("Debe proporcionar al menos un ID válido de Producto de la Venta.");

            try
            {
                await _service.ActivarAsync(ids);
                return Ok($"El Detalle ha sido activado correctamente.");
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

        [HttpPatch("desactivar")]
        public async Task<IActionResult> Desactivar([FromBody] IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                return BadRequest("Debe proporcionar al menos un ID válido de Producto de la Venta.");

            try
            {
                await _service.DesactivarAsync(ids);
                return Ok($"El Detalle ha sido desactivado correctamente.");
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

        [HttpGet("{ventaId}")]
        public async Task<ActionResult<IEnumerable<DetalleVentaPaginadoDTO>>> ObtenerDetallesPorVenta(int ventaId)
        {
            if (ventaId <= 0)
                return BadRequest($"El ID de la Venta no es válido.");

            try
            {
                var response = await _service.ObtenerDetallesPaginadosPorVenta(ventaId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }
    }
}
