using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BusinessLogicLayer.Services.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using BusinessLogicLayer.Options;

namespace BusinessLogicLayer.Services.Implementions;

public class JwtService(IOptions<JwtOptions> options) : IJwtService
{
    private readonly JwtOptions _settings = options.Value;

    public SymmetricSecurityKey GenerateSymmetricSecurityKey()
    {
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
    }

    public string GenerateJwt(IEnumerable<Claim> claims)
    {
        DateTime now = DateTime.Now;
        JwtSecurityToken jwt = new(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            notBefore: now,
            claims: claims,
            expires: now.AddMinutes(_settings.LifeTimeInMins),
            signingCredentials: new SigningCredentials(GenerateSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256)
        );
        string encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);
        return encodedJwt;
    }
}