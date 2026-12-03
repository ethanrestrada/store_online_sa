using API.Security;
using Microsoft.AspNetCore.Authorization;
using Business.Interfaces.Usuarios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Usuarios
{
    [Route("api/[controller]")]
    [Authorize(Policy = SecurityPolicies.Administrator)]
    [ApiController]
    public class BackupController : ControllerBase
    {
        private readonly IBackupService _backupService;
        public BackupController(IBackupService backupService)
        {
            _backupService = backupService;
        }

        [HttpPost("ejecutar")]
        public async Task<IActionResult> EjecutarBackup()
        {
            await _backupService.GenerarBackupAsync();
            return Ok("Backup generado y subido a Supabase correctamente.");

        }

    }
}
