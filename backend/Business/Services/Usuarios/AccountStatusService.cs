using Common.DTOs;
using Business.Interfaces.Usuarios;
using Data.Repositories.Interfaces.Usuarios;
using Data.Repositories.Interfaces.Ventas;

namespace Business.Services.Usuarios;

public sealed class AccountStatusService(IUsuarioRepository usuarios, IClienteRepository clientes)
    : IAccountStatusService
{
    public async Task<AccountIdentity?> GetActiveIdentityAsync(string actorType, int id)
    {
        if (id <= 0)
            return null;

        if (actorType == "employee")
        {
            var user = await usuarios.ObtenerPorIdAsync(id);
            return user is { Activo: true, Rol: not null } && user.SucursalID > 0
                ? new(user.UsuarioID, actorType, user.NombreUsuario, user.SucursalID,
                    user.RolID, user.Rol.Nombre.Trim().ToLowerInvariant())
                : null;
        }
        if (actorType == "customer")
        {
            var client = await clientes.ObtenerPorIdAsync(id);
            return client is { Activo: true }
                ? new(client.ClienteID, actorType, client.NombreUsuario)
                : null;
        }
        return null;
    }
}