using API.Security;
using Business.Services.Pedidos;
using Common.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Pedidos;

[ApiController]
[Route("api/pedidos")]
[Authorize(Policy = SecurityPolicies.CustomerOrEmployee)]
public sealed class PedidosController(PedidoService service) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = SecurityPolicies.Customer)]
    public async Task<IActionResult> Crear(PedidoPostDTO request) => Ok(await service.CrearAsync(request));
    [HttpPost("desde-carrito")]
    [Authorize(Policy = SecurityPolicies.Customer)]
    public async Task<IActionResult> DesdeCarrito(PedidoDesdeCarritoDTO request) => Ok(await service.CrearDesdeCarritoAsync(request));
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id) => Ok(await service.ObtenerAsync(id));
    [HttpGet]
    public async Task<IActionResult> Listar(string? estado = null, int pageNumber = 1, int pageSize = 10,
        int? sucursalId = null, [FromQuery] DocumentoFiltrosDTO? filtros = null)
        => Ok(await service.ListarAsync(estado, pageNumber, pageSize, sucursalId, filtros));
    [HttpPost("{id:int}/convertir")]
    [Authorize(Policy = SecurityPolicies.Employee)]
    public async Task<IActionResult> Convertir(int id) => Ok(await service.ConvertirAsync(id));
    [HttpPost("{id:int}/anular")]
    public async Task<IActionResult> Anular(int id) => Ok(await service.AnularAsync(id));
}
