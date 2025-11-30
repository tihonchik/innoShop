using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BusinessLogicLayer.Options;
using DataAccessLayer.Entities;
using BusinessLogicLayer.Services.Abstractions;

namespace BusinessLogicLayer.Services.Implementions;

public class UserService(UserManager<UserEntity> _userManager) : IUserService
{
    public async Task<IdentityResult> AddUserAsync(UserEntity userEntity)
    {
        IdentityResult result = await _userManager.CreateAsync(userEntity);
        return result;
    }

    public async Task<IdentityResult> DeleteUserAsync(string id)
    {
        UserEntity userEntity = await _userManager.FindByIdAsync(id) ?? throw new KeyNotFoundException();
        IdentityResult result = await _userManager.DeleteAsync(userEntity);

        return result;
    }

    public async Task<IEnumerable<UserEntity>> GetAllUsersAsync()
    {
        IEnumerable<UserEntity> usersEntity = await _userManager.Users.ToListAsync();
        return usersEntity;
    }

    public async Task<UserEntity> GetUserByEmailAsync(string email)
    {
        return await _userManager.FindByEmailAsync(email) ?? throw new KeyNotFoundException();
    }

    public async Task<UserEntity> GetUserByIdAsync(string id)
    {
        return await _userManager.FindByIdAsync(id) ?? throw new KeyNotFoundException();
    }

    public async Task<UserEntity> GetUserByIdWithOutGlobalFilterAsync(string id)
    {
        return await _userManager.Users.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == id) ?? throw new KeyNotFoundException();
    }

    public async Task<IdentityResult> RestoreUserAsync(string id)
    {
        UserEntity userEntity = await GetUserByIdWithOutGlobalFilterAsync(id);

        if (!userEntity.SoftDelete) throw new ArgumentException();

        userEntity.SoftDelete = false;
        IdentityResult result = await _userManager.UpdateAsync(userEntity);
        return result;
    }

    public async Task<IdentityResult> SoftDeleteUserAsync(string id)
    {
        UserEntity userEntity = await GetUserByIdWithOutGlobalFilterAsync(id);
        IList<string> roles = await _userManager.GetRolesAsync(userEntity);

        if (roles.Contains(Roles.Admin)) throw new ArgumentException();
        if (userEntity.SoftDelete) throw new ArgumentException();

        userEntity.SoftDelete = true;
        IdentityResult result = await _userManager.UpdateAsync(userEntity);
        return result;
    }

    public async Task<IdentityResult> UpdateUserAsync(UserEntity updatedUserEntity, string id)
    {
        UserEntity existingUserEntity = await GetUserByIdAsync(id);
        existingUserEntity.UserName = updatedUserEntity.UserName;
        existingUserEntity.UserLastName = updatedUserEntity.UserLastName;
        existingUserEntity.DateOfBirth = updatedUserEntity.DateOfBirth;

        IdentityResult result = await _userManager.UpdateAsync(existingUserEntity);
        return result;
    }
}

