using Common.Shared;
using Microsoft.AspNetCore.Authorization;
using Common.DTOs;
using Business.Interfaces.Sucursales;
using Business.Shared;
using Entities.Sucursales;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Sucursales
{
    [Route("api/[controller]")]
    [ApiController]
    public class SucursalesController : ControllerBase
    {
        private readonly ISucursalService _service;

        public SucursalesController(ISucursalService service)
        {
            _service = service;
        }

        [Authorize(Policy = API.Security.SecurityPolicies.Administrator)]
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] SucursalDTO sucursal)
        {
            if (sucursal is null)
                return BadRequest("La Sucursal no puede ser nulo.");

            await _service.AgregarAsync(sucursal);
            return Ok("Sucursal agregada correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.Administrator)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] SucursalDTO sucursal)
        {
            if (sucursal is null)
                return BadRequest("La Sucursal no puede ser nulo.");

            if (id <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");

            await _service.ActualizarAsync(id, sucursal);
            return Ok($"La Sucursal ha sido actualizado correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.Administrator)]
        [HttpPatch("{id}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");

            await _service.ActivarAsync(id);
            return Ok($"La Sucursal ha sido activada correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.Administrator)]
        [HttpPatch("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");

            await _service.DesactivarAsync(id);
            return Ok($"La Sucursal ha sido desactivada correctamente.");

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Sucursal?>> ObtenerPorId(int id)
        {
            var response = await _service.ObtenerPorIdAsync(id);

            if (response is null)
                return NotFound($"No se encontró el Producto.");

            return Ok(response);

        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<SucursalListadoDTO>>> ObtenerSucursales(
            [FromQuery] string filtro = "todos",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? busqueda = null,
            [FromQuery] string orderBy = "nombre asc")
        {
            var response = await _service.ObtenerSucursalesAsync(filtro, pageNumber, pageSize, busqueda, orderBy);
            return Ok(response);

        }

        [HttpGet("buscar")]
        public async Task<ActionResult<List<SucursalBusquedaDTO>>> BuscarSucursal(
            [FromQuery] string? busqueda = null)
        {
            var response = await _service.BuscarSucursal(busqueda);
            return Ok(response);

        }
    }
}
