using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using User.Service.BusinessLogicLayer.Services;
using User.Service.BusinessLogicLayer.Models;
using User.Service.PresentationLayer.Dtos;

namespace User.Service.PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService _service, IMapper _mapper) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult<IEnumerable<UserCreatedDto>>> GetAllUsersAsync()
    {
        IEnumerable<UserModel> usersModel = await _service.GetAllUsersAsync();
        IEnumerable<UserCreatedDto> usersDto = _mapper.Map<IEnumerable<UserCreatedDto>>(usersModel);

        return Ok(usersDto);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult<UserCreatedDto>> GetUserByIdAsync([FromRoute] string id)
    {
        UserModel userModel = await _service.GetUserByIdAsync(id);
        UserCreatedDto userDto = _mapper.Map<UserCreatedDto>(userModel);
        return Ok(userDto);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<UserCreatedDto>> AddUserAsync([FromBody] UserCreatingDto userCreatingDto)
    {
        UserModel userModel = _mapper.Map<UserModel>(userCreatingDto);
        userModel = await _service.AddUserAsync(userModel);
        UserCreatedDto userCreatedDto = _mapper.Map<UserCreatedDto>(userModel);
        return Created(nameof(GetUserByIdAsync) + $"/{userCreatedDto.Id}", userCreatedDto);
    }

    [HttpPut]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult> UpdateUserAsync([FromBody] UserCreatingDto userUpdated)
    {
        UserModel userModel = _mapper.Map<UserModel>(userUpdated);
        await _service.UpdateUserAsync(userModel);
        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> DeleteUserAsync([FromRoute] string id)
    {
        await _service.DeleteUserAsync(id);
        return Ok();
    }
}