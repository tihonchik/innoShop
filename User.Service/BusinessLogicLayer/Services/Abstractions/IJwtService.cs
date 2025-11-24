using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace BusinessLogicLayer.Services.Abstractions;

public interface IJwtService
{
    public SymmetricSecurityKey GenerateSymmetricSecurityKey();

    public string GenerateJwt(IEnumerable<Claim> claims);
}