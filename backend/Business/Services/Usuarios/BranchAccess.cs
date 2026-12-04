using Business.Interfaces.Usuarios;
using Business.Shared;

namespace Business.Services.Usuarios;

public sealed class BranchAccess(ICurrentActor actor)
{
    public int UserId => actor.IsEmployee && actor.UserId > 0
        ? actor.UserId : throw new AccessDeniedException();
    public bool IsAdministrator => actor.IsAdministrator;

    public int Require(int branchId)
    {
        _ = UserId;
        if (branchId <= 0)
            throw new ArgumentException("La sucursal debe ser positiva.");
        if (!actor.IsAdministrator && branchId != actor.BranchId)
            throw new AccessDeniedException();
        return branchId;
    }

    public int Resolve(int? branchId) => Require(branchId is > 0 ? branchId.Value : actor.BranchId);

    public void RequireEither(int source, int destination)
    {
        _ = UserId;
        if (!actor.IsAdministrator && actor.BranchId != source && actor.BranchId != destination)
            throw new AccessDeniedException();
    }
}