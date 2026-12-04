using Data.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/tienda")]
[AllowAnonymous]
public sealed class TiendaController(TiendaQueries queries) : ControllerBase
{
    [HttpGet("sucursales")]
    public async Task<IActionResult> Sucursales() => Ok(await queries.SucursalesAsync());
    [HttpGet("productos/{id:int}/disponibilidad")]
    public async Task<IActionResult> Disponibilidad(int id) => Ok(await queries.DisponibilidadAsync(id));
    [HttpPost("sucursales/{id:int}/disponibilidad")]
    public async Task<IActionResult> Stock(int id, [FromBody] int[] ids) => Ok(await queries.StockAsync(id, ids));
    [HttpGet("productos")]
    public async Task<IActionResult> Buscar(int sucursalId, string? busqueda = null) => Ok(await queries.BuscarAsync(sucursalId, busqueda));
}
