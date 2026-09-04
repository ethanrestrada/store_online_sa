using Business.DTOs;
using Business.Interfaces.Ventas;
using Business.Shared;
using Entities.Ventas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Controllers.Ventas
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _service;
        private readonly IConfiguration _config;


        public ClientesController(IClienteService service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDTO usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                return BadRequest("El nombre de usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario.Contrasena))
                return BadRequest("La contraseña es obligatoria.");

            try
            {
                var response = await _service.Autenticar(usuario);

                if (response == null)
                    return Unauthorized("Credenciales inválidas.");

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]!));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    expires: DateTime.Now.AddHours(12),
                    signingCredentials: creds
                );

                return Ok(new
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    Usuario = response,
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] ClienteDTO cliente)
        {
            if (cliente is null)
                return BadRequest("El Cliente no puede ser nulo.");


            try
            {
                await _service.AgregarAsync(cliente);
                return Ok("Cliente agregado correctamente.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }

        [HttpPost("registrar-con-token")]
        public async Task<IActionResult> RegistrarConToken([FromBody] ClienteDTO cliente)
        {
            if (cliente is null)
                return BadRequest("El Cliente no puede ser nulo.");

            try
            {
                var (clienteID, token) = await _service.AgregarConTokenAsync(cliente);

                return Ok(new
                {
                    ClienteID = clienteID,
                    Token = token
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DbUpdateException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ClienteDTO cliente)
        {
            if (cliente == null)
                return BadRequest("El Cliente no puede ser nulo.");

            if (id <= 0)
                return BadRequest($"El ID del Cliente no es válido.");

            try
            {
                await _service.ActualizarAsync(id, cliente);
                return Ok($"El Cliente ha sido actualizado correctamente.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.Message}");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (DbUpdateException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }

        [HttpPatch("{id}/activar")]
        public async Task<IActionResult> Activar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Cliente no es válido.");

            try
            {
                await _service.ActivarAsync(id);
                return Ok($"El Cliente ha sido activado correctamente.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.Message}");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }

        [HttpPatch("{id}/desactivar")]
        public async Task<IActionResult> Desactivar(int id)
        {
            if (id <= 0)
                return BadRequest($"El ID del Cliente no es válido.");

            try
            {
                await _service.DesactivarAsync(id);
                return Ok($"El Cliente ha sido desactivado correctamente.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.Message}");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente?>> ObtenerPorId(int id)
        {
            try
            {
                var response = await _service.ObtenerPorIdAsync(id);

                if (response is null)
                    return NotFound($"No se encontró el Cliente.");

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound($"{ex.Message}");
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ClienteListadoDTO>>> ObtenerTodos(
            [FromQuery] string filtro = "todos",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "nombre asc",
            [FromQuery] string? busqueda = null)
        {
            try
            {
                if (pageNumber <= 0) pageNumber = 1;
                if (pageSize <= 0) pageSize = 10;

                var response = await _service.ObtenerTodos(
                    filtro, pageNumber, pageSize, orderBy, busqueda);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest($"{ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }

        [HttpGet("buscar")]
        public ActionResult<IEnumerable<ClienteListadoDTO>> BuscarCliente(
            [FromQuery] string? busqueda = null
            )
        {
            try
            {
                var response = _service.BuscarClientes(busqueda);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex.Message}" });
            }
        }
    }
}
