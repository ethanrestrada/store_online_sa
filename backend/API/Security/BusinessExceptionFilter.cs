using Business.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace API.Security;

public sealed class BusinessExceptionFilter(ILogger<BusinessExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        context.Result = context.Exception switch
        {
            AccessDeniedException => new ForbidResult(),
            UnauthorizedAccessException => new UnauthorizedObjectResult(new { mensaje = "Credenciales inválidas." }),
            Common.Shared.ConflictException => new ConflictObjectResult(new { mensaje = context.Exception.Message }),
            Common.Shared.FeatureUnavailableException => new ObjectResult(new { mensaje = context.Exception.Message }) { StatusCode = 503 },
            KeyNotFoundException => new NotFoundObjectResult(new { mensaje = context.Exception.Message }),
            ArgumentException => new BadRequestObjectResult(new { mensaje = context.Exception.Message }),
            _ => new ObjectResult(new { mensaje = "Ocurrió un error interno." }) { StatusCode = 500 }
        };

        if (context.Result is ObjectResult { StatusCode: 500 })
            logger.LogError(context.Exception, "Error no controlado al procesar {Path}", context.HttpContext.Request.Path);
        
        context.ExceptionHandled = context.Result is not null;
    }
}
