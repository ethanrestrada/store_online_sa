using Microsoft.AspNetCore.Authorization;
using Common.DTOs;
using Business.Interfaces.Productos;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Productos
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoPromocionController : ControllerBase
    {
        private readonly IProductoPromocionService _service;

        public ProductoPromocionController(IProductoPromocionService service)
        {
            _service = service;
        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] List<ProductoPromocionPostDTO> productos)
        {
            if (productos is null || productos.Count == 0)
                return BadRequest("Ningún producto para agregar");

            await _service.AgregarAsync(productos);
            return Ok("Productos agregados a la Promoción correctamente.");

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPatch("activar")]
        public async Task<IActionResult> Activar([FromBody] IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                return BadRequest("Debe proporcionar al menos un ID válido de Producto de la Promoción.");

            await _service.ActivarAsync(ids);
            return Ok(new
            {
                mensaje = "Los Productos de la Promoción fueron activados correctamente."
            });

        }

        [Authorize(Policy = API.Security.SecurityPolicies.CatalogManager)]
        [HttpPatch("desactivar")]
        public async Task<IActionResult> Desactivar([FromBody] IEnumerable<int> ids)
        {
            if (ids is null || !ids.Any())
                return BadRequest("Debe proporcionar al menos un ID válido de Producto de la Promoción.");

            await _service.DesactivarAsync(ids);
            return Ok(new
            {
                mensaje = "Los Productos de la Promoción fueron desactivados correctamente."
            });

        }


        [HttpGet("promocion/{promocionId}")]
        public async Task<ActionResult<IEnumerable<ProductoPromocionDTO>>> ObtenerInventariosPorProducto(int promocionId)
        {
            if (promocionId <= 0)
                return BadRequest($"El ID de la Promoción no es válido.");

            var response = await _service.ObtenerProductosPorPromocion(promocionId);
            return Ok(response);

        }
    }
}