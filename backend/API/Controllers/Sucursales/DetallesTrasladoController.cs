using Common.DTOs;
using Business.Interfaces.Sucursales;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Sucursales
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetallesTrasladoController : ControllerBase
    {
        private readonly IDetalleTrasladoService _service;

        public DetallesTrasladoController(IDetalleTrasladoService service)
        {
            _service = service;
        }

        [HttpGet("{trasladoId}")]
        public async Task<ActionResult<IEnumerable<TrasladoDetalleGetDTO>>> ObtenerDetallesPorVenta(int trasladoId)
        {
            if (trasladoId <= 0)
                return BadRequest($"El ID de la Venta no es válido.");

            var response = await _service.ObtenerDetallesPorTraslado(trasladoId);

            return Ok(response);

        }
    }
}
