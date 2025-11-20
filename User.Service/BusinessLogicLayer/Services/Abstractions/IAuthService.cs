using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using User.Service.DataAccessLayer.Entities;

namespace User.Service.BusinessLogicLayer.Services;

public interface IAuthService
{
    public Task<IdentityResult> RegisterAsync(UserEntity userEntity, string password);

    public Task<string> LoginAsync(string email, string password);

    public Task<IdentityResult> ConfirmEmailAsync(string email, string code);

    public Task<string> GetCodeConfirmEmailAsync(string email);

    public Task<string> ForgotPasswordAsync(string email);

    public Task<IdentityResult> ResetPasswordAsync(string email, string newPassword, string code);
}