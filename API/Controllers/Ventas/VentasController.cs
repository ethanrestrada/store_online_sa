using Business.DTOs;
using Business.Interfaces.Ventas;
using Business.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Printing;

namespace API.Controllers.Ventas
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentasController : ControllerBase
    {
        private readonly IVentaService _service;

        public VentasController(IVentaService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] VentaPostDTO venta)
        {
            if (venta is null)
                return BadRequest("La Venta no puede ser nulo.");
            
            if (venta.Detalles.Count == 0)
                return BadRequest("Al menos un producto es requerido para la Venta.");

            try
            {
                await _service.AgregarAsync(venta);
                return Ok("Venta agregada correctamente.");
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
        public async Task<IActionResult> Actualizar(int id, [FromBody] VentaPutDTO venta)
        {
            if (venta is null)
                return BadRequest("La Venta no puede ser nulo.");

            if (id <= 0)
                return BadRequest($"El ID de la Venta no es válido.");

            try
            {
                await _service.ActualizarAsync(id, venta);
                return Ok($"La Venta ha sido actualizado correctamente.");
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
                return BadRequest($"El ID de la Venta no es válido.");

            try
            {
                await _service.CambiarEstadoAsync(id, estado);
                return Ok($"El estado de la Venta ha sido actualizado correctamente.");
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
        public async Task<ActionResult<VentaGetDTO?>> ObtenerPorId(int id)
        {
            try
            {
                var response = await _service.ObtenerPorIdAsync(id);

                if (response is null)
                    return NotFound($"No se encontró la Venta.");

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
        public async Task<ActionResult<PagedResult<VentaPaginadaDTO>>> ObtenerVentasPaginados(
            [FromQuery] int sucursalID = 0,
            [FromQuery] string filtro = "todos",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "nombre asc",
            [FromQuery] string? busqueda = null)
        {
            if (sucursalID <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");

            try
            {
                var response = await _service.ObtenerTodos(
                    sucursalID, filtro, pageNumber, pageSize, orderBy, busqueda);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }

        [HttpGet("serie")]
        public async Task<ActionResult<string>> ObtenerSerie()
        {
            try
            {
                var response = await _service.GenerarSerieVentaAsync();
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }
    }
}
