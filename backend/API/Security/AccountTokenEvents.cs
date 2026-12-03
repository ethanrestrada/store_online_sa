using System.Globalization;
using Business.Interfaces.Usuarios;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace API.Security;

public sealed class AccountTokenEvents(IAccountStatusService accounts) : JwtBearerEvents
{
    public override async Task TokenValidated(TokenValidatedContext context)
    {
        var principal = context.Principal!;
        var actor = principal.FindFirst("actor_type")?.Value;
        
        if (!int.TryParse(principal.FindFirst("sub")?.Value, NumberStyles.None,
            CultureInfo.InvariantCulture, out var id) || actor is not ("employee" or "customer"))
        {
            context.Fail("Identidad de sesión inválida.");
            return;
        }

        var current = await accounts.GetActiveIdentityAsync(actor, id);
        
        if (current is null || current.Name != principal.FindFirst("name")?.Value ||
            (actor == "employee" &&
                (current.BranchId?.ToString(CultureInfo.InvariantCulture) != principal.FindFirst("branch_id")?.Value ||
                 current.RoleId?.ToString(CultureInfo.InvariantCulture) != principal.FindFirst("role_id")?.Value ||
                 current.Role != principal.FindFirst("role")?.Value)))
        {
            context.Fail("La cuenta está inactiva o la sesión debe renovarse.");
        }
    }
}
