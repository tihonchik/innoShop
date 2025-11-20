using Microsoft.AspNetCore.Identity;
using User.Service.DataAccessLayer.Entities;

namespace User.Service.BusinessLogicLayer.Services;

public interface IRoleService
{
    public Task<IdentityResult> AddToRoleAsync(UserEntity userEntity, string roleName);

    public Task<IdentityResult> AddToRolesAsync(UserEntity userEntity, IEnumerable<string> rolesName);

    public Task<IdentityResult> RemoveFromRoleAsync(UserEntity userEntity, string roleName);

    public Task<IdentityResult> RemoveFromRolesAsync(UserEntity userEntity, IEnumerable<string> rolesName);
}