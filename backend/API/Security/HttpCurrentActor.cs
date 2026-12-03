using Business.Interfaces.Usuarios;

namespace API.Security;

public sealed class HttpCurrentActor(IHttpContextAccessor accessor) : ICurrentActor
{
    private System.Security.Claims.ClaimsPrincipal? User => accessor.HttpContext?.User;
    public int UserId => int.TryParse(User?.FindFirst("sub")?.Value, out var id) ? id : 0;
    public int BranchId => int.TryParse(User?.FindFirst("branch_id")?.Value, out var id) ? id : 0;
    public bool IsEmployee => User?.Identity?.IsAuthenticated == true && User.FindFirst("actor_type")?.Value == "employee";
    public bool IsCustomer => User?.Identity?.IsAuthenticated == true && User.FindFirst("actor_type")?.Value == "customer";
    public bool IsAdministrator => IsEmployee && User!.IsInRole("administrador");
}
