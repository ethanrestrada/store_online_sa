namespace Entities.Usuarios
{
    public class Backup
    {
        public int BackupID
        {
            get; set;
        }
        public string Tipo { get; set; } = string.Empty;
        public DateTime Fecha
        {
            get; set;
        }
        public string Estado { get; set; } = string.Empty;
        public int UsuarioID
        {
            get; set;
        }
    }
}