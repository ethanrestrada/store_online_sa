using Common.Shared;
using API.Security;
using Business.Interfaces.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Common.DTOs;
using Business.Interfaces.Ventas;
using Business.Shared;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Ventas
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _service;
        private readonly ITokenService _tokens;


        public ClientesController(IClienteService service, ITokenService tokens)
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

            var token = _tokens.CreateToken(new AccountIdentity(response.ClienteID, "customer", response.NombreUsuario));

            return Ok(new
            {
                Token = token,
                Usuario = response,
            });

        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] ClienteDTO cliente)
        {
            if (cliente is null)
                return BadRequest("El Cliente no puede ser nulo.");


            await _service.AgregarAsync(cliente);
            return Ok("Cliente agregado correctamente.");

        }

        [AllowAnonymous]
        [HttpPost("registrar-con-token")]
        public async Task<IActionResult> RegistrarConToken([FromBody] ClienteDTO cliente)
        {
            if (cliente is null)
                return BadRequest("El Cliente no puede ser nulo.");

            var clienteID = await _service.RegistrarAsync(cliente);
            var usuario = await _service.ObtenerPorIdAsync(clienteID)
                ?? throw new InvalidOperationException("No se pudo recuperar el cliente registrado.");
            var token = _tokens.CreateToken(new AccountIdentity(usuario.ClienteID, "customer", usuario.NombreUsuario));

            return Ok(new
            {
                ClienteID = clienteID,
                Token = token,
                Usuario = usuario
            });

        }

        [Authorize(Policy = SecurityPolicies.CustomerOrEmployee)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ClienteDTO cliente)
        {
            if (User.FindFirst("actor_type")?.Value == "customer" &&
                User.FindFirst("sub")?.Value != id.ToString(System.Globalization.CultureInfo.InvariantCulture))
                return Forbid();

            if (cliente == null)
                return BadRequest("El Cliente no puede ser nulo.");

            if (id <= 0)
                return BadRequest($"El ID del Cliente no es válido.");

            await _service.ActualizarAsync(id, cliente);
            return Ok($"El Cliente ha sido actualizado correctamente.");

        }

        [HttpPatch("{id}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Cliente no es válido.");

            await _service.ActivarAsync(id);
            return Ok($"El Cliente ha sido activado correctamente.");

        }

        [HttpPatch("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Cliente no es válido.");

            await _service.DesactivarAsync(id);
            return Ok($"El Cliente ha sido desactivado correctamente.");

        }

        [Authorize(Policy = SecurityPolicies.CustomerOrEmployee)]
        [HttpGet("{id}")]
        public async Task<ActionResult<ClienteGetDTO?>> ObtenerPorId(int id)
        {
            if (User.FindFirst("actor_type")?.Value == "customer" &&
                User.FindFirst("sub")?.Value != id.ToString(System.Globalization.CultureInfo.InvariantCulture))
                return Forbid();

            var response = await _service.ObtenerPorIdAsync(id);

            if (response is null)
                return NotFound($"No se encontró el Cliente.");

            return Ok(response);

        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ClienteListadoDTO>>> ObtenerTodos(
            [FromQuery] string filtro = "todos",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "nombre asc",
            [FromQuery] string? busqueda = null)
        {
            Common.Shared.Pagination.Validate(pageNumber, pageSize);

            var response = await _service.ObtenerTodos(
                filtro, pageNumber, pageSize, orderBy, busqueda);
            return Ok(response);

        }

        [HttpGet("buscar")]
        public ActionResult<IEnumerable<ClienteListadoDTO>> BuscarCliente(
            [FromQuery] string? busqueda = null
            )
        {
            var response = _service.BuscarClientes(busqueda);
            return Ok(response);

        }
    }
}
