using Common.Shared;
using Common.DTOs;
using Business.Interfaces.Ventas;
using Business.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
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

            await _service.AgregarAsync(venta);
            return Ok("Venta agregada correctamente.");

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] VentaPutDTO venta)
        {
            if (venta is null)
                return BadRequest("La Venta no puede ser nulo.");

            if (id <= 0)
                return BadRequest($"El ID de la Venta no es válido.");

            await _service.ActualizarAsync(id, venta);
            return Ok($"La Venta ha sido actualizado correctamente.");

        }

        [HttpPatch("{id}/estado")]
        public async Task<IActionResult> Activar(int id, [FromBody] string estado)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Venta no es válido.");

            await _service.CambiarEstadoAsync(id, estado);
            return Ok($"El estado de la Venta ha sido actualizado correctamente.");

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VentaGetDTO?>> ObtenerPorId(int id)
        {
            var response = await _service.ObtenerPorIdAsync(id);

            if (response is null)
                return NotFound($"No se encontró la Venta.");

            return Ok(response);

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

            var response = await _service.ObtenerTodos(
                sucursalID, filtro, pageNumber, pageSize, orderBy, busqueda);
            return Ok(response);

        }

        [HttpGet("serie")]
        public async Task<ActionResult<string>> ObtenerSerie()
        {
            var response = await _service.GenerarSerieVentaAsync();
            return Ok(response);

        }
    }
}
