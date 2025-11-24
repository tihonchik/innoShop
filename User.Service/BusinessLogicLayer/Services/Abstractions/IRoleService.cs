using Microsoft.AspNetCore.Identity;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Services.Abstractions;

public interface IRoleService
{
    public Task<IdentityResult> AddToRoleAsync(UserEntity userEntity, string roleName);

    public Task<IdentityResult> AddToRolesAsync(UserEntity userEntity, IEnumerable<string> rolesName);

    public Task<IdentityResult> RemoveFromRoleAsync(UserEntity userEntity, string roleName);

    public Task<IdentityResult> RemoveFromRolesAsync(UserEntity userEntity, IEnumerable<string> rolesName);
}