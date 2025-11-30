using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using BusinessLogicLayer.Services.Abstractions;
using BusinessLogicLayer.Options;
using PresentationLayer.Dtos;
using DataAccessLayer.Entities;
using Greet;

namespace PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IMapper _mapper, IUserService _userService, Greeter.GreeterClient _client) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = $"{Roles.User}, {Roles.Admin}")]
    public async Task<ActionResult<UserCreatedWithIdDto>> GetUsersAsync()
    {
        IEnumerable<UserEntity> users = await _userService.GetAllUsersAsync();

        IEnumerable<UserCreatedWithIdDto> usersDto = _mapper.Map<IEnumerable<UserCreatedWithIdDto>>(users);
        return Ok(usersDto);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = $"{Roles.User}, {Roles.Admin}")]
    public async Task<ActionResult<UserCreatedWithIdDto>> GetUserByIdAsync([FromRoute] string id)
    {
        UserEntity userEntity = await _userService.GetUserByIdAsync(id);

        UserCreatedWithIdDto userDto = _mapper.Map<UserCreatedWithIdDto>(userEntity);
        return Ok(userDto);
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Admin}")]
    public async Task<ActionResult<UserCreatedWithIdDto>> AddUserAsync([FromBody] UserCreatingDto userCreatingDto)
    {
        UserEntity userEntity = _mapper.Map<UserEntity>(userCreatingDto);
        IdentityResult result = await _userService.AddUserAsync(userEntity);
        if (!result.Succeeded) return BadRequest(result.Errors);

        UserCreatedWithIdDto userCreatedDto = _mapper.Map<UserCreatedWithIdDto>(userEntity);
        return Created(nameof(GetUserByIdAsync) + $"/{userCreatedDto.Id}", userCreatedDto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = $"{Roles.User}, {Roles.Admin}")]
    public async Task<ActionResult> UpdateUserAsync([FromBody] UserCreatedWithoutIdDto userUpdated, [FromRoute] string id)
    {
        UserEntity userEntity = _mapper.Map<UserEntity>(userUpdated);
        IdentityResult result = await _userService.UpdateUserAsync(userEntity, id);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = $"{Roles.Admin}")]
    public async Task<ActionResult> DeleteUserAsync([FromRoute] string id)
    {
        IdentityResult result = await _userService.DeleteUserAsync(id);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpPatch("softDelete/{id}")]
    [Authorize(Roles = $"{Roles.Admin}")]
    public async Task<ActionResult> SoftDeleteUserAsync([FromRoute] string id)
    {
        IdentityResult result = await _userService.SoftDeleteUserAsync(id);
        if (!result.Succeeded) return BadRequest(result.Errors);

        BoolReply reply = await _client.SoftDeleteProductsByUserIdAsync(new UserIdRequest() { UserId = id });
        if (!reply.Successed)
        {
            await _userService.RestoreUserAsync(id);
            return BadRequest();
        }

        return Ok();
    }

    [HttpPatch("restore/{id}")]
    [Authorize(Roles = $"{Roles.Admin}")]
    public async Task<ActionResult> RestoreUserAsync([FromRoute] string id)
    {
        IdentityResult result = await _userService.RestoreUserAsync(id);
        if (!result.Succeeded) return BadRequest(result.Errors);

        BoolReply reply = await _client.RestoreProductsByUserIdAsync(new UserIdRequest() { UserId = id });
        if (!reply.Successed)
        {
            await _userService.SoftDeleteUserAsync(id);
            return BadRequest();
        }

        return Ok();
    }
}