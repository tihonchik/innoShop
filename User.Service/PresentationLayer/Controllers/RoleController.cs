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
[Authorize(Roles = Roles.Admin)]
public class RoleController(UserManager<UserEntity> _userManager) : ControllerBase
{
    [HttpPost("addToRole")]
    [Authorize]
    public async Task<ActionResult> AddToRole([FromBody] RoleMove roleMove)
    {
        UserEntity? userEntity = await _userManager.FindByEmailAsync(roleMove.Email);
        if (userEntity is null) return BadRequest();
        IdentityResult result = await _userManager.AddToRoleAsync(userEntity, roleMove.NameRole);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpPost("removeFromRole")]
    [Authorize]
    public async Task<ActionResult> RemoveFromRole([FromBody] RoleMove roleMove)
    {
        UserEntity? userEntity = await _userManager.FindByEmailAsync(roleMove.Email);
        if (userEntity is null) return BadRequest();
        IdentityResult result = await _userManager.RemoveFromRoleAsync(userEntity, roleMove.NameRole);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpPost("addToRoles")]
    [Authorize]
    public async Task<ActionResult> AddToRoles([FromBody] RolesMove roleMove)
    {
        UserEntity? userEntity = await _userManager.FindByEmailAsync(roleMove.Email);
        if (userEntity is null) return BadRequest();
        IdentityResult result = await _userManager.AddToRolesAsync(userEntity, roleMove.NameRoles);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpPost("removeFromRoles")]
    [Authorize]
    public async Task<ActionResult> RemoveFromRoles([FromBody] RolesMove roleMove)
    {
        UserEntity? userEntity = await _userManager.FindByEmailAsync(roleMove.Email);
        if (userEntity is null) return BadRequest();
        IdentityResult result = await _userManager.RemoveFromRolesAsync(userEntity, roleMove.NameRoles);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }
}