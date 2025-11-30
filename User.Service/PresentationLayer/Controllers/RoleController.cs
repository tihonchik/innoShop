using BusinessLogicLayer.Options;
using BusinessLogicLayer.Services.Abstractions;
using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Dtos.Roles;

namespace PresentationLayer.Controllers;

[Controller]
[Route("api/[controller]")]
[Authorize(Roles = $"{Roles.Admin}")]
public class RoleController(IUserService _userService, IRoleService _roleService) : ControllerBase
{
    [HttpPost("addToRole")]
    public async Task<ActionResult> AddToRoleAsync([FromBody] RoleMove roleMove)
    {
        UserEntity userEntity = await _userService.GetUserByIdAsync(roleMove.Id);
        IdentityResult result = await _roleService.AddToRoleAsync(userEntity, roleMove.NameRole);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpDelete("removeFromRole")]
    public async Task<ActionResult> RemoveFromRoleAsync([FromBody] RoleMove roleMove)
    {
        UserEntity userEntity = await _userService.GetUserByIdAsync(roleMove.Id);
        IdentityResult result = await _roleService.RemoveFromRoleAsync(userEntity, roleMove.NameRole);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpPost("addToRoles")]
    public async Task<ActionResult> AddToRolesAsync([FromBody] RolesMove roleMove)
    {
        UserEntity userEntity = await _userService.GetUserByIdAsync(roleMove.Id);
        IdentityResult result = await _roleService.AddToRolesAsync(userEntity, roleMove.NameRoles);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpDelete("removeFromRoles")]
    public async Task<ActionResult> RemoveFromRolesAsync([FromBody] RolesMove roleMove)
    {
        UserEntity userEntity = await _userService.GetUserByIdAsync(roleMove.Id);
        IdentityResult result = await _roleService.RemoveFromRolesAsync(userEntity, roleMove.NameRoles);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }
}