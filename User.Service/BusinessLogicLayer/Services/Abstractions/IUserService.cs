using Microsoft.AspNetCore.Identity;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Services.Abstractions;

public interface IUserService
{
    public Task<IEnumerable<UserEntity>> GetAllUsersAsync();

    public Task<UserEntity> GetUserByIdAsync(string id);

    public Task<UserEntity> GetUserByIdWithOutGlobalFilterAsync(string id);

    public Task<UserEntity> GetUserByEmailAsync(string id);

    public Task<IdentityResult> AddUserAsync(UserEntity userEntity);

    public Task<IdentityResult> UpdateUserAsync(UserEntity userEntity, string id);

    public Task<IdentityResult> DeleteUserAsync(string email);

    public Task<IdentityResult> SoftDeleteUserAsync(string id);

    public Task<IdentityResult> RestoreUserAsync(string id);
}