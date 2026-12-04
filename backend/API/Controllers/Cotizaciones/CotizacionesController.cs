using API.Security;
using Business.Interfaces.Cotizaciones;
using Common.DTOs;
using Common.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Cotizaciones;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = SecurityPolicies.CustomerOrEmployee)]
public sealed class CotizacionesController(ICotizacionService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CotizacionGetDTO>> Agregar([FromBody] CotizacionPostDTO request)
    {
        var quote = await service.AgregarAsync(request);
        return CreatedAtAction(nameof(ObtenerPorId), new
        {
            id = quote.CotizacionID
        }, quote);
    }

    [HttpPost("desde-carrito")]
    [Authorize(Policy = SecurityPolicies.Customer)]
    public async Task<ActionResult<CotizacionGetDTO>> AgregarDesdeCarrito([FromBody] CotizacionDesdeCarritoDTO request)
    {
        var quote = await service.AgregarDesdeCarritoAsync(request.SucursalID);
        return CreatedAtAction(nameof(ObtenerPorId), new
        {
            id = quote.CotizacionID
        }, quote);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CotizacionGetDTO>> ObtenerPorId(int id) => Ok(await service.ObtenerPorIdAsync(id));

    [HttpGet]
    public async Task<ActionResult<PagedResult<CotizacionListadoDTO>>> ObtenerTodas(
        [FromQuery] int? clienteId = null, [FromQuery] int? sucursalId = null, [FromQuery] string? estado = null,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10,
        [FromQuery] DocumentoFiltrosDTO? filtros = null) =>
        Ok(await service.ObtenerTodasAsync(clienteId, sucursalId, estado, pageNumber, pageSize, filtros));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CotizacionGetDTO>> Actualizar(int id, [FromBody] CotizacionPutDTO request) =>
        Ok(await service.ActualizarAsync(id, request));

    [HttpPatch("{id:int}/estado")]
    public async Task<ActionResult<CotizacionGetDTO>> CambiarEstado(int id, [FromBody] CotizacionEstadoDTO request) =>
        Ok(await service.CambiarEstadoAsync(id, request.Estado));
}