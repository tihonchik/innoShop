using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace User.Service.BusinessLogicLayer.Services;

public static class JwtService
{
    public const string KEY = "goida_bru_innowise_oxlabistin_goida_goida";

    public const string ISSUER = "eflkjweljfw";

    public const string AUDIENCE = "vlkndvnwhfuiew";

    public const int LIFETIMEINMINS = 10;

    public static SymmetricSecurityKey GenerateSymmetricSecurityKey()
    {

        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY));
    }

    public static string GenerateJwt(IEnumerable<Claim> claims)
    {
        DateTime now = DateTime.Now;
        JwtSecurityToken jwt = new JwtSecurityToken(
            issuer: ISSUER,
            audience: AUDIENCE,
            notBefore: now,
            claims: claims,
            expires: now.AddMinutes(LIFETIMEINMINS),
            signingCredentials: new SigningCredentials(GenerateSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256)
        );
        string encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);
        return encodedJwt;
    }
}