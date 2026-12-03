using Common.DTOs;

namespace Business.Interfaces.Usuarios;

public interface ITokenService
{
    string CreateToken(AccountIdentity identity);
}
