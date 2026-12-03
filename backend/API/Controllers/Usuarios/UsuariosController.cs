using Common.Shared;
using API.Security;
using Business.Interfaces.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Common.DTOs;
using Business.Shared;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Usuarios
{
    [Authorize(Policy = SecurityPolicies.Administrator)]
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _service;
        private readonly ITokenService _tokens;

        public UsuariosController(IUsuarioService service, ITokenService tokens)
        {
            _service = service;
            _tokens = tokens;
        }

        [AllowAnonymous]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("login")]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDTO usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                return BadRequest("El nombre de usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Contrasena))
                return BadRequest("La contraseña es obligatoria.");

            var response = await _service.Autenticar(usuario);

            if (response == null)
                return Unauthorized("Credenciales inválidas.");

            var token = _tokens.CreateToken(new AccountIdentity(response.UsuarioID, "employee", response.NombreUsuario,
                response.Sucursal.SucursalID, response.Rol.RolID, response.Rol.Nombre.Trim().ToLowerInvariant()));

            return Ok(new
            {
                Token = token,
                Usuario = response,
            });

        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] UsuarioPostDTO usuario)
        {
            if (usuario == null)
                return BadRequest("El Usuario no puede ser nulo.");

            await _service.AgregarAsync(usuario);
            return Ok("Usuario agregado correctamente.");

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] UsuarioAlterDTO usuario)
        {
            if (usuario == null)
                return BadRequest("El Usuario no puede ser nulo.");

            if (id <= 0)
                return BadRequest($"El ID del Usuario no es válido.");

            await _service.ActualizarAsync(id, usuario);
            return Ok($"El Usuario ha sido actualizado correctamente.");

        }

        [HttpPatch("{id}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Usuario no es válido.");

            await _service.ActivarAsync(id);
            return Ok($"El Usuario ha sido activado correctamente.");

        }

        [HttpPatch("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Usuario no es válido.");

            await _service.DesactivarAsync(id);
            return Ok($"El Usuario ha sido desactivado correctamente.");

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioGetDTO?>> ObtenerPorId(int id)
        {
            var response = await _service.ObtenerPorIdAsync(id);
            return Ok(response);

        }

        [HttpGet("roles")]
        public async Task<ActionResult<UsuarioGetDTO?>> ObtenerRoles()
        {
            var response = await _service.ObtenerRolesAsync();
            return Ok(response);

        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<UsuarioPaginadoDTO>>> ObtenerUsuariosPaginados(
            [FromQuery] int sucursalID = 0,
            [FromQuery] string filtro = "todos",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "nombre asc",
            [FromQuery] string? busqueda = null)
        {
            if (sucursalID <= 0)
                return BadRequest($"El ID de la Sucursal no es válido.");

            var response = await _service.ObtenerUsuariosPaginadosAsync(
                sucursalID, filtro, pageNumber, pageSize, orderBy, busqueda);
            return Ok(response);

        }
    }
}
