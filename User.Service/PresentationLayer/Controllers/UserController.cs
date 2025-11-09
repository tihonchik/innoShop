using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using User.Service.BusinessLogicLayer.Models;
using User.Service.BusinessLogicLayer.Services;
using User.Service.PresentationLayer.Dtos;

namespace User.Service.PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService _service, IMapper _mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserCreatedDto>>> GetAllUsersAsync()
    {
        IEnumerable<UserModel> usersModel = await _service.GetAllUsersAsync();
        IEnumerable<UserCreatedDto> usersDto = _mapper.Map<IEnumerable<UserCreatedDto>>(usersModel);

        return Ok(usersDto);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserCreatedDto>> GetUserByIdAsync([FromRoute] int id)
    {
        UserModel userModel = await _service.GetUserByIdAsync(id);
        UserCreatedDto userDto = _mapper.Map<UserCreatedDto>(userModel);
        return Ok(userDto);
    }

    [HttpPost]
    public async Task<ActionResult<UserCreatedDto>> AddUserAsync([FromBody] UserCreatingDto userCreatingDto)
    {
        UserModel userModel = _mapper.Map<UserModel>(userCreatingDto);
        userModel = await _service.AddUserAsync(userModel);
        UserCreatedDto userCreatedDto = _mapper.Map<UserCreatedDto>(userModel);
        return Created(nameof(GetUserByIdAsync) + $"/{userCreatedDto.Id}", userCreatedDto);
    }

    [HttpPut]
    public async Task<ActionResult> UpdateUserAsync([FromBody] UserCreatingDto userUpdated)
    {
        UserModel userModel = _mapper.Map<UserModel>(userUpdated);
        await _service.UpdateUserAsync(userModel);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUserAsync([FromRoute] int id)
    {
        await _service.DeleteUserAsync(id);
        return Ok();
    }
}