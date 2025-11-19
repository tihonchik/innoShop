using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace User.Service.BusinessLogicLayer.Services;

public interface IJwtService
{
    public SymmetricSecurityKey GenerateSymmetricSecurityKey();

    public string GenerateJwt(IEnumerable<Claim> claims);
}