using Business.DTOs;
using Business.Interfaces.Usuarios;
using Business.Shared;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Usuarios
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private readonly ILogService _service;

        public LogsController(ILogService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<LogDTO>>> ObtenerLogsPaginados(
            [FromQuery] int sucursalId = 0,
            [FromQuery] string filtro = "recientes",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "fecha asc")
        {
            try
            {
                if (sucursalId <= 0)
                    return BadRequest($"El ID de la Sucursal no es válido.");

                var response = await _service.ObtenerLogsPaginadosAsync(
                    sucursalId, filtro, pageNumber, pageSize, orderBy);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }
    }
}
