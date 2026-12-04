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
        public async Task<IActionResult> EjecutarBackup(CancellationToken cancellationToken)
        {
            await _backupService.GenerarBackupAsync(cancellationToken);
            return Ok(new
            {
                mensaje = "Respaldo generado y almacenado correctamente."
            });

        }

    }
}