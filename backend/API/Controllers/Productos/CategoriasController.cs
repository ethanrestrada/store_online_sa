using Microsoft.AspNetCore.Authorization;
using Business.Interfaces.Productos;
using Entities.Productos;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Productos
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaProductoService _service;

        public CategoriasController(ICategoriaProductoService service)
        {
            _service = service;
        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("El nombre de la Categoria no puede estar vacío.");

            await _service.AgregarAsync(nombre);
            return Ok("Categoria agregada correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpGet("administracion")]
        public async Task<IActionResult> Administracion([FromServices] Data.Queries.CategoriaMantenimientoQueries queries,
            string filtro = "activo", int pageNumber = 1, int pageSize = 10, string? busqueda = null) =>
            Ok(await queries.Listar(filtro, pageNumber, pageSize, busqueda));

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpGet("administracion/{id:int}")]
        public async Task<IActionResult> ConsultarAdministracion(int id, [FromServices] Data.Queries.CategoriaMantenimientoQueries queries) => Ok(await queries.Obtener(id));

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] string nuevoNombre)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Categoria no es válido.");

            if (string.IsNullOrWhiteSpace(nuevoNombre))
                return BadRequest("El nuevo nombre de la Categoria no puede estar vacío.");

            await _service.ActualizarAsync(id, nuevoNombre);
            return Ok($"La Categoria ha sido actualizada correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPatch("{id}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Categoria no es válido.");

            await _service.ActivarAsync(id);
            return Ok($"La Categoria ha sido activada correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPatch("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID de la Categoria no es válido.");

            await _service.DesactivarAsync(id);
            return Ok($"La Categoria ha sido desactivada correctamente.");

        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaProducto>>> ObtenerTodos()
        {
            var response = await _service.ObtenerTodosAsync();

            return Ok(response);

        }
    }
}
