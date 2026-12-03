using Common.DTOs;

namespace Business.Interfaces.Usuarios;

public interface IAccountStatusService
{
    Task<AccountIdentity?> GetActiveIdentityAsync(string actorType, int id);
}
