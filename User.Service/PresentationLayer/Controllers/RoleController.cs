using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using User.Service.BusinessLogicLayer.Options;
using User.Service.BusinessLogicLayer.Services;
using User.Service.DataAccessLayer.Entities;
using User.Service.PresentationLayer.Dtos;

namespace User.Service.PresentationLayer.Controllers;

[Controller]
[Route("api/[controller]")]
[Authorize]
public class RoleController(UserService _userService, RoleService _roleService) : ControllerBase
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