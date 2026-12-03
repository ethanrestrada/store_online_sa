using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Common.DTOs;
using Business.Interfaces.Usuarios;
using Microsoft.IdentityModel.Tokens;

namespace API.Security;

public sealed class JwtTokenService(IConfiguration configuration) : ITokenService
{
    public string CreateToken(AccountIdentity identity)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, identity.Id.ToString(CultureInfo.InvariantCulture)),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("actor_type", identity.ActorType),
            new("name", identity.Name)
        };

        if (identity.ActorType == "employee")
        {
            claims.Add(new("branch_id", identity.BranchId!.Value.ToString(CultureInfo.InvariantCulture)));
            claims.Add(new("role_id", identity.RoleId!.Value.ToString(CultureInfo.InvariantCulture)));
            claims.Add(new("role", identity.Role!));
        }

        var now = DateTime.UtcNow;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!));
        var token = new JwtSecurityToken(configuration["Jwt:Issuer"], configuration["Jwt:Audience"],
            claims, now, now.AddHours(12), new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
