using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Org.BouncyCastle.Asn1.Crmf;
using User.Service.BusinessLogicLayer.Options;
using User.Service.DataAccessLayer.Entities;

namespace User.Service.BusinessLogicLayer.Services;

public class AuthService(UserManager<UserEntity> _userManager, IJwtService _jwtService, IUserService _userService) : IAuthService
{
    public async Task<IdentityResult> ConfirmEmailAsync(string email, string code)
    {
        UserEntity userEntity = await _userService.GetUserByEmailAsync(email);

        IdentityResult result = await _userManager.ConfirmEmailAsync(userEntity, code);

        return result;
    }

    public async Task<string> LoginAsync(string email, string password)
    {
        UserEntity userEntity = await _userService.GetUserByEmailAsync(email);
        bool result = await _userManager.CheckPasswordAsync(userEntity, password);

        if (!result) throw new UnauthorizedAccessException();

        List<Claim> claims = await GetClaimsIdentity(userEntity);

        string jwt = _jwtService.GenerateJwt(claims);

        return jwt;
    }

    public async Task<IdentityResult> RegisterAsync(UserEntity userEntity, string password)
    {
        userEntity.UserName = userEntity.Email;

        IdentityResult result = await _userManager.CreateAsync(userEntity, password);
        if (!result.Succeeded) return result;

        IdentityResult resultRole = await _userManager.AddToRoleAsync(userEntity, Roles.User);
        if (!resultRole.Succeeded)
        {
            await _userManager.DeleteAsync(userEntity);
            return resultRole;
        }

        return result;

    }

    public async Task<string> GetCodeConfirmEmailAsync(string email)
    {
        UserEntity userEntity = await _userService.GetUserByEmailAsync(email);
        if (userEntity.EmailConfirmed) throw new ArgumentException();

        string confirmCode = await _userManager.GenerateEmailConfirmationTokenAsync(userEntity);

        return confirmCode;
    }

    public async Task<string> ForgotPasswordAsync(string email)
    {
        UserEntity userEntity = await _userService.GetUserByEmailAsync(email);
        if (userEntity.EmailConfirmed) throw new ArgumentException();

        string forgotCode = await _userManager.GeneratePasswordResetTokenAsync(userEntity);

        return forgotCode;
    }

    public async Task<IdentityResult> ResetPasswordAsync(string email, string newPassword, string code)
    {
        UserEntity userEntity = await _userService.GetUserByEmailAsync(email);
        if (await _userManager.CheckPasswordAsync(userEntity, newPassword)) throw new ArgumentException();

        IdentityResult result = await _userManager.ResetPasswordAsync(userEntity, code, newPassword);

        return result;
    }

    private async Task<List<Claim>> GetClaimsIdentity(UserEntity userEntity)
    {
        IList<string> roles = await _userManager.GetRolesAsync(userEntity);

        List<Claim> claims = [new Claim(ClaimTypes.NameIdentifier, userEntity.Id)];
        foreach (string role in roles)
        {
            claims.Add(new Claim(ClaimsIdentity.DefaultRoleClaimType, role));
        }

        return claims;
    }
}