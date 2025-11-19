using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using User.Service.BusinessLogicLayer.Services;
using User.Service.PresentationLayer.Dtos;
using Microsoft.AspNetCore.Identity;
using User.Service.DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using User.Service.BusinessLogicLayer.Options;

namespace User.Service.PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IMapper _mapper, UserManager<UserEntity> _userManager) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult<UserCreatedWithIdDto>> GetUsersAsync()
    {
        IEnumerable<UserEntity> users = await _userManager.Users.ToListAsync();

        IEnumerable<UserCreatedWithIdDto> usersDto = _mapper.Map<IEnumerable<UserCreatedWithIdDto>>(users);
        return Ok(usersDto);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult<UserCreatedWithIdDto>> GetUserByIdAsync([FromRoute] string id)
    {
        UserEntity? userEntity = await _userManager.FindByIdAsync(id);
        if (userEntity is null) return BadRequest();

        UserCreatedWithIdDto userDto = _mapper.Map<UserCreatedWithIdDto>(userEntity);
        return Ok(userDto);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<UserCreatedWithIdDto>> AddUserAsync([FromBody] UserCreatingDto userCreatingDto)
    {
        UserEntity userEntity = _mapper.Map<UserEntity>(userCreatingDto);
        IdentityResult result = await _userManager.CreateAsync(userEntity);
        if (!result.Succeeded) return BadRequest(result.Errors);

        UserCreatedWithIdDto userCreatedDto = _mapper.Map<UserCreatedWithIdDto>(userEntity);
        return Created(nameof(GetUserByIdAsync) + $"/{userCreatedDto.Id}", userCreatedDto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult> UpdateUserAsync([FromBody] UserCreatedWithoutIdDto userUpdated, [FromRoute] string id)
    {
        UserEntity? userEntity = await _userManager.FindByIdAsync(id);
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

    [HttpPatch("softDelete/{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> SoftDeleteUserAsync([FromRoute] string id)
    {
        UserEntity? userEntity = await _userManager.FindByIdAsync(id);
        if (userEntity is null) return BadRequest();

        if (userEntity.SoftDelete) return BadRequest();

        userEntity.SoftDelete = true;
        IdentityResult result = await _userManager.UpdateAsync(userEntity);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpPatch("restore/{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> RestoreUserAsync([FromRoute] string id)
    {
        UserEntity? userEntity = await _userManager.FindByIdAsync(id);
        if (userEntity is null) return BadRequest();

        if (!userEntity.SoftDelete) return BadRequest();

        userEntity.SoftDelete = false;
        IdentityResult result = await _userManager.UpdateAsync(userEntity);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }
}