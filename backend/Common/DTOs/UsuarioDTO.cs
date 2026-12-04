using Entities.Usuarios;

namespace Common.DTOs
{
    public class UsuarioDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ImagenUrl { get; set; } = string.Empty;
    }

    public class UsuarioAlterDTO : UsuarioDTO
    {
        public int RolID
        {
            get; set;
        }
        public string? Contrasena { get; set; } = string.Empty;
    }

    public class UsuarioPostDTO : UsuarioAlterDTO
    {
        public int SucursalID
        {
            get; set;
        }
    }

    public class UsuarioGetDTO : UsuarioDTO
    {
        public int UsuarioID
        {
            get; set;
        }
        public bool Activo
        {
            get; set;
        }
        public SucursalUsuarioLogin Sucursal { get; set; } = null!;
        public Rol Rol { get; set; } = null!;
    }

    public class LoginDTO
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
    }

    public class UsuarioPaginadoDTO
    {
        public bool Activo
        {
            get; set;
        }
        public int UsuarioID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public string NombreRol { get; set; } = string.Empty;
        public string ImagenUrl { get; set; } = string.Empty;
    }

    public class SucursalUsuarioLogin
    {
        public int SucursalID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;

    }
}