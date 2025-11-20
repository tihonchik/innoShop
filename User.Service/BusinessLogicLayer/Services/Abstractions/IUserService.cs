using Microsoft.AspNetCore.Identity;
using User.Service.DataAccessLayer.Entities;

namespace User.Service.BusinessLogicLayer.Services;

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