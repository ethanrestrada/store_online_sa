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
    public class MarcasController : ControllerBase
    {
        private readonly IMarcaService _service;

        public MarcasController(IMarcaService service)
        {
            _service = service;
        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] MarcaAlterDTO marca)
        {
            if (string.IsNullOrWhiteSpace(marca.Nombre))
                return BadRequest("El nombre de la Marca no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(marca.ImagenUrl))
                return BadRequest("La imagen de la Marca no puede estar vacío.");

            await _service.AgregarAsync(marca);
            return Ok("Marca agregada correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] MarcaAlterDTO marca)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Marca no es válido.");

            if (string.IsNullOrWhiteSpace(marca.Nombre))
                return BadRequest("El nuevo nombre de la Marca no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(marca.ImagenUrl))
                return BadRequest("La nueva imagen de la Marca no puede estar vacío.");

            await _service.ActualizarAsync(id, marca);
            return Ok($"La Marca ha sido actualizada correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPatch("{id}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Marca no es válido.");

            await _service.ActivarAsync(id);
            return Ok($"La Marca ha sido activada correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPatch("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Marca no es válido.");

            await _service.DesactivarAsync(id);
            return Ok($"La Marca ha sido desactivada correctamente.");

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MarcaGetDTO?>> ObtenerPorId(int id)
        {
            var response = await _service.ObtenerPorIdAsync(id);

            if (response is null)
                return NotFound($"No se encontró la Marca.");

            return Ok(response);

        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult<IEnumerable<MarcaDTO>> ObtenerTodos()
        {
            var response = _service.ObtenerTodosAsync();
            return Ok(response);

        }

        [AllowAnonymous]
        [HttpGet("con-imagen")]
        public ActionResult<IEnumerable<MarcaDTO>> ObtenerTodosConImagen()
        {
            var response = _service.ObtenerTodosConImagenAsync();
            return Ok(response);

        }

        [HttpGet("paginados")]
        public async Task<ActionResult<PagedResult<MarcaPaginadaDTO>>> ObtenerMarcasPaginadas(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "nombre asc",
            [FromQuery] string filtro = "todos",
            [FromQuery] string? busqueda = null)
        {
            Common.Shared.Pagination.Validate(pageNumber, pageSize);

            var response = await _service.ObtenerTodosPaginados(
                pageNumber, pageSize, orderBy, filtro, busqueda);
            return Ok(response);

        }
    }
}
