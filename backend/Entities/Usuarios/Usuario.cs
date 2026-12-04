using Entities.Sucursales;

namespace Entities.Usuarios
{
    public class Usuario
    {
        public int UsuarioID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        [System.Text.Json.Serialization.JsonIgnore]
        public string Contrasena { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ImagenUrl { get; set; } = string.Empty;
        public DateTime CreadoEl
        {
            get; set;
        }
        public bool Activo
        {
            get; set;
        }
        public int RolID
        {
            get; set;
        }
        public int SucursalID
        {
            get; set;
        }

        // Objetos de navegacion
        public Rol Rol { get; set; } = null!;
        public Sucursal Sucursal { get; set; } = null!;
    }
}