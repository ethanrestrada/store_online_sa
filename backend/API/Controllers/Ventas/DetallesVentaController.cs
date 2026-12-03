using Common.DTOs;
using Business.Interfaces.Ventas;
using Business.Shared;
using Microsoft.AspNetCore.Mvc;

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

            await _service.AgregarAsync(detalles);
            return Ok("Detalles agregados correctamente.");

        }

        [HttpPut]
        public async Task<IActionResult> Actualizar([FromBody] List<DetalleVentaDTO> detalles)
        {
            if (detalles == null || detalles.Count == 0)
                return BadRequest("Ningún detalle para actualizar.");

            await _service.ActualizarAsync(detalles);
            return Ok("Detalles actualizados correctamente.");

        }

        [HttpPatch("activar")]
        public async Task<IActionResult> Activar([FromBody] IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                return BadRequest("Debe proporcionar al menos un ID válido de Producto de la Venta.");

            await _service.ActivarAsync(ids);
            return Ok($"El Detalle ha sido activado correctamente.");

        }

        [HttpPatch("desactivar")]
        public async Task<IActionResult> Desactivar([FromBody] IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                return BadRequest("Debe proporcionar al menos un ID válido de Producto de la Venta.");

            await _service.DesactivarAsync(ids);
            return Ok($"El Detalle ha sido desactivado correctamente.");

        }

        [HttpGet("{ventaId}")]
        public async Task<ActionResult<IEnumerable<DetalleVentaPaginadoDTO>>> ObtenerDetallesPorVenta(int ventaId)
        {
            if (ventaId <= 0)
                return BadRequest($"El ID de la Venta no es válido.");

            var response = await _service.ObtenerDetallesPaginadosPorVenta(ventaId);

            return Ok(response);

        }
    }
}
