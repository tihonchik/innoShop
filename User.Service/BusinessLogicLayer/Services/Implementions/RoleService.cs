using Microsoft.AspNetCore.Identity;
using User.Service.DataAccessLayer.Entities;

namespace User.Service.BusinessLogicLayer.Services;

public class RoleService(UserManager<UserEntity> _userManager) : IRoleService
{
    public async Task<IdentityResult> AddToRoleAsync(UserEntity userEntity, string roleName)
    {
        return await _userManager.AddToRoleAsync(userEntity, roleName);
    }

    public async Task<IdentityResult> AddToRolesAsync(UserEntity userEntity, IEnumerable<string> rolesName)
    {
        return await _userManager.AddToRolesAsync(userEntity, rolesName);
    }

    public async Task<IdentityResult> RemoveFromRoleAsync(UserEntity userEntity, string roleName)
    {
        return await _userManager.RemoveFromRoleAsync(userEntity, roleName);
    }

    public async Task<IdentityResult> RemoveFromRolesAsync(UserEntity userEntity, IEnumerable<string> rolesName)
    {
        return await _userManager.RemoveFromRolesAsync(userEntity, rolesName);
    }
}