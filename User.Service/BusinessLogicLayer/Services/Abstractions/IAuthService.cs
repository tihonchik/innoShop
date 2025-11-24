using Microsoft.AspNetCore.Identity;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Services.Abstractions;

public interface IAuthService
{
    public Task<IdentityResult> RegisterAsync(UserEntity userEntity, string password);

    public Task<string> LoginAsync(string email, string password);

    public Task<IdentityResult> ConfirmEmailAsync(string email, string code);

    public Task<string> GetCodeConfirmEmailAsync(string email);

    public Task<string> ForgotPasswordAsync(string email);

    public Task<IdentityResult> ResetPasswordAsync(string email, string newPassword, string code);
}