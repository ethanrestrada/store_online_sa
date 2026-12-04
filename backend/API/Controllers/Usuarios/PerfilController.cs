using API.Security;
using Business.Interfaces.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Usuarios;

[ApiController]
[Authorize(Policy = SecurityPolicies.Employee)]
[Route("api/usuarios/actual")]
public class PerfilController(IUsuarioService service, ICurrentActor actor) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Obtener() => Ok(await service.ObtenerPorIdAsync(actor.UserId));
}
