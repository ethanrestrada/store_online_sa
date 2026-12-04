namespace Common.DTOs
{
    public class ClienteDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
    }

    public class ClienteListadoDTO
    {
        public bool Activo
        {
            get; set;
        }
        public int ClienteID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
    }

    public class ClienteGetDTO : ClienteLoginDTO
    {
        public string ImagenUrl { get; set; } = string.Empty;
        public DateTime FechaRegistro
        {
            get; set;
        }
        public bool Activo
        {
            get; set;
        }
    }

    public class ClienteLoginDTO
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public int ClienteID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
    }
}