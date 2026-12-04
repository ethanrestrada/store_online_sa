using API.Security;
using Business.Services.Usuarios;
using Data.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace API.Controllers.Ventas;

[ApiController]
[Route("api/reportes")]
[Authorize(Policy = SecurityPolicies.CatalogManager)]
public sealed class ReportesController(ReporteQueries queries, BranchAccess access) : ControllerBase
{
    private int? Scope(int? sucursalId)
    {
        if (sucursalId is <= 0)
            throw new ArgumentException("La sucursal debe ser positiva.");
        return access.IsAdministrator ? sucursalId.HasValue ? access.Require(sucursalId.Value) : null : access.Resolve(sucursalId);
    }
    [HttpGet("clientes-frecuentes")]
    public async Task<IActionResult> ClientesFrecuentes([FromQuery, BindRequired] DateOnly fechaDesde, [FromQuery, BindRequired] DateOnly fechaHasta,
        int? sucursalId = null, int pageNumber = 1, int pageSize = 10)
        => Ok(await queries.ClientesFrecuentes(fechaDesde, fechaHasta, Scope(sucursalId), pageNumber, pageSize));

    [HttpGet("compras")]
    public async Task<IActionResult> Compras([FromQuery, BindRequired] DateOnly fechaDesde, [FromQuery, BindRequired] DateOnly fechaHasta,
        int? sucursalId = null, int? clienteId = null, int pageNumber = 1, int pageSize = 10)
        => Ok(await queries.ComprasPorRango(fechaDesde, fechaHasta, Scope(sucursalId), clienteId, pageNumber, pageSize));
}