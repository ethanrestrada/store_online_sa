using Business.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Usuarios
{
    [Route("api/[controller]")]
    [ApiController]
    public class BackupController : ControllerBase
    {
        private readonly BackupService _backupService;
        public BackupController(BackupService backupService)
        {
            _backupService = backupService;
        }

        [HttpPost("ejecutar")]
        public async Task<IActionResult> EjecutarBackup()
        {
            try
            {
                await _backupService.GenerarBackupAsync();
                return Ok("Backup generado y subido a Supabase correctamente.");
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Ocurrió un error interno: {ex}" });
            }
        }

    }
}
