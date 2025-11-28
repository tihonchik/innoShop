using Microsoft.AspNetCore.Identity;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Services.Abstractions;

public interface IAuthService
{
    public Task<IdentityResult> RegisterAsync(UserEntity userEntity, string password);

    public Task<string> LoginAsync(string email, string password);

    public Task<IdentityResult> ConfirmEmailAsync(string email, string code);

    public Task<(string, string)> GetCodeConfirmEmailAuthAsync(string userId);

    public Task<string> GetCodeConfirmEmailByEmailAsync(string email);

    public Task<string> ForgotPasswordAsync(string email);

    public Task<(string, string)> ForgotPasswordAuthAsync(string userId);

    public Task<IdentityResult> ResetPasswordAsync(string email, string newPassword, string code);

    public Task<IdentityResult> ResetPasswordAuthAsync(string userId, string newPassword, string code);

    public Task<bool> CheckEmailConfirmation(string userId);
}