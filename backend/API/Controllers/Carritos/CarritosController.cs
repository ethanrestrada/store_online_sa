using API.Security;
using Business.Interfaces.Carritos;
using Common.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Carritos;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = SecurityPolicies.Customer)]
public sealed class CarritosController(ICarritoService service) : ControllerBase
{
    [HttpGet("actual")]
    public async Task<ActionResult<CarritoGetDTO>> ObtenerActual() => Ok(await service.ObtenerActualAsync());

    [HttpPut("actual")]
    public async Task<ActionResult<CarritoGetDTO>> Guardar([FromBody] CarritoGuardarDTO request) =>
        Ok(await service.GuardarAsync(request));

    [HttpPut("actual/productos/{productoId:int}")]
    public async Task<ActionResult<CarritoGetDTO>> GuardarProducto(int productoId, [FromBody] CarritoCantidadDTO request) =>
        Ok(await service.GuardarProductoAsync(productoId, request.Cantidad));

    [HttpPost("actual/importar")]
    public async Task<ActionResult<CarritoGetDTO>> Importar([FromBody] CarritoGuardarDTO request) =>
        Ok(await service.ImportarAsync(request));

    [HttpDelete("actual/productos/{productoId:int}")]
    public async Task<IActionResult> EliminarProducto(int productoId)
    {
        await service.EliminarProductoAsync(productoId);
        return NoContent();
    }

    [HttpDelete("actual")]
    public async Task<IActionResult> Vaciar()
    {
        await service.VaciarAsync();
        return NoContent();
    }
}
