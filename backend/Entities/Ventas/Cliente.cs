namespace Entities.Ventas
{
    public class Cliente
    {
        public int ClienteID
        {
            get; set;
        }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string ImagenUrl { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        [System.Text.Json.Serialization.JsonIgnore]
        public string Contrasena { get; set; } = string.Empty;
        public DateTime FechaRegistro
        {
            get; set;
        }
        public bool Activo
        {
            get; set;
        }
    }
}