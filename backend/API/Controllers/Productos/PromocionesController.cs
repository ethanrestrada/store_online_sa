using Common.Shared;
using Microsoft.AspNetCore.Authorization;
using Common.DTOs;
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

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] PromocionPostDTO promocion)
        {
            if (promocion is null)
                return BadRequest("El Producto no puede ser nulo.");

            if (promocion.Productos is null || promocion.Productos.Count == 0)
                return BadRequest("La Promoción debe iniciar con al menos un Producto.");

            await _service.AgregarAsync(promocion);
            return Ok("Promoción agregada correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] PromocionDTO promocion)
        {
            if (promocion == null)
                return BadRequest("La Promoción no puede ser nulo.");

            if (id <= 0)
                return BadRequest($"El ID de la Promoción no es válido.");

            await _service.ActualizarAsync(id, promocion);
            return Ok($"La Promoción ha sido actualizado correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPatch("{id}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Promoción no es válido.");

            await _service.ActivarAsync(id);
            return Ok($"La Promoción ha sido activada correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPatch("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Promoción no es válido.");

            await _service.DesactivarAsync(id);
            return Ok($"La Promoción ha sido desactivada correctamente.");

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Promocion?>> ObtenerPorId(int id)
        {
            var response = await _service.ObtenerPorIdAsync(id);

            if (response is null)
                return NotFound($"No se encontró la Promoción.");

            return Ok(response);

        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<PromocionPaginadoDTO>>> ObtenerTodos(
            [FromQuery] string filtro = "todos",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "nombre asc",
            [FromQuery] string? busqueda = null)
        {
            Common.Shared.Pagination.Validate(pageNumber, pageSize);

            var response = await _service.ObtenerTodos(
                filtro, pageNumber, pageSize, orderBy, busqueda);
            return Ok(response);

        }
    }
}
