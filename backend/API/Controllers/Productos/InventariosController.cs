using Common.DTOs;
using Business.Interfaces.Productos;
using Business.Shared;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Productos
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventariosController : ControllerBase
    {
        private readonly IInventarioService _service;

        public InventariosController(IInventarioService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] List<InventarioPostDTO> inventarios)
        {
            if (inventarios is null || inventarios.Count == 0)
                return BadRequest("Ningún inventario para agregar");

            await _service.AgregarAsync(inventarios);
            return Ok("Inventarios agregados correctamente.");

        }

        [HttpPut]
        public async Task<IActionResult> Actualizar([FromBody] List<InventarioPutDTO> inventarios)
        {
            if (inventarios == null || inventarios.Count == 0)
                return BadRequest("Ningún inventario para actualizar.");

            await _service.ActualizarAsync(inventarios);
            return Ok("Inventarios actualizados correctamente.");

        }

        [HttpPatch("{id}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Inventario no es válido.");

            await _service.ActivarAsync(id);
            return Ok($"El Inventario ha sido activado correctamente.");

        }

        [HttpPatch("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Inventario no es válido.");

            await _service.DesactivarAsync(id);
            return Ok($"El Inventario ha sido desactivado correctamente.");

        }

        [HttpGet("producto/{productoId}")]
        public async Task<ActionResult<IEnumerable<InventarioDTO>>> ObtenerInventariosPorProducto(int productoId)
        {
            if (productoId <= 0)
                return BadRequest($"El ID del Producto no es válido.");

            var response = await _service.ObtenerInventariosPorProducto(productoId);
            return Ok(response);

        }

        [HttpGet("sucursal/{sucursalId}")]
        public ActionResult<IEnumerable<InventarioSucursalDTO>> ObtenerInventariosPorSucursal(int sucursalId)
        {
            if (sucursalId <= 0)
                return BadRequest($"El ID del Producto no es válido.");

            var response = _service.ObtenerInventariosPorSucursal(sucursalId);

            return Ok(response);

        }

        [HttpGet("producto-sucursal/{productoId}/{sucursalId}")]
        public async Task<ActionResult<InventarioPutDTO?>> ObtenerPorProductoYSucursal(int productoId, int sucursalId)
        {
            if (productoId <= 0)
                return BadRequest($"El ID del Producto no es válido.");

            if (sucursalId <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");

            var response = await _service.ObtenerPorProductoYSucursalAsync(productoId, sucursalId);
            return Ok(response);

        }


        [HttpPost("stock-por-sucursal/{sucursalId}")]
        public async Task<IActionResult> ObtenerStockPorSucursal(int sucursalId, [FromBody] IEnumerable<int> productoIds)
        {
            var result = await _service.ObtenerStockPorProductosYSucursalAsync(productoIds, sucursalId);
            return Ok(result);

        }

    }
}
