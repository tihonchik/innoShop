using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using User.Service.BusinessLogicLayer.Services;
using User.Service.BusinessLogicLayer.Models;
using User.Service.PresentationLayer.Dtos;
using Microsoft.AspNetCore.Identity;
using User.Service.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace User.Service.PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IMapper _mapper, UserManager<UserEntity> _userManager) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult<UserCreatedDto>> GetUsersAsync()
    {
        IEnumerable<UserEntity> users = await _userManager.Users.ToListAsync();

        IEnumerable<UserCreatedDto> usersDto = _mapper.Map<IEnumerable<UserCreatedDto>>(users);
        return Ok(usersDto);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult<UserCreatedDto>> GetUserByIdAsync([FromRoute] string id)
    {
        UserEntity? userEntity = await _userManager.FindByIdAsync(id);
        if (userEntity is null) return BadRequest();

        UserCreatedDto userDto = _mapper.Map<UserCreatedDto>(userEntity);
        return Ok(userDto);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<UserCreatedDto>> AddUserAsync([FromBody] UserCreatingDto userCreatingDto)
    {
        UserEntity userEntity = _mapper.Map<UserEntity>(userCreatingDto);
        IdentityResult result = await _userManager.CreateAsync(userEntity);
        if (!result.Succeeded) return BadRequest(result.Errors);

        UserCreatedDto userCreatedDto = _mapper.Map<UserCreatedDto>(userEntity);
        return Created(nameof(GetUserByIdAsync) + $"/{userCreatedDto.Id}", userCreatedDto);
    }

    [HttpPut]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult> UpdateUserAsync([FromBody] UserCreatedDto userUpdated)
    {
        UserEntity? userEntity = await _userManager.FindByIdAsync(userUpdated.Id);
        if (userEntity is null) return BadRequest();

        userEntity = _mapper.Map<UserEntity>(userUpdated);
        IdentityResult result = await _userManager.UpdateAsync(userEntity);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> DeleteUserAsync([FromRoute] string id)
    {
        UserEntity? userEntity = await _userManager.FindByIdAsync(id);
        if (userEntity is null) return BadRequest();

        IdentityResult result = await _userManager.DeleteAsync(userEntity);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpDelete("softDelete/{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> SoftDeleteUserAsync([FromRoute] string id)
    {
        UserEntity? userEntity = await _userManager.FindByIdAsync(id);
        if (userEntity is null) return BadRequest();

        userEntity.SoftDelete = true;
        IdentityResult result = await _userManager.UpdateAsync(userEntity);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpPut("restore/{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> RestoreUserAsync([FromRoute] string id)
    {
        UserEntity? userEntity = await _userManager.FindByIdAsync(id);
        if (userEntity is null) return BadRequest();

        userEntity.SoftDelete = false;
        IdentityResult result = await _userManager.UpdateAsync(userEntity);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }
}