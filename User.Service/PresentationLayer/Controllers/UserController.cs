using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using User.Service.BusinessLogicLayer.Models;
using User.Service.BusinessLogicLayer.Services;
using User.Service.PresentationLayer.Dtos;

namespace User.Service.PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService _service, IMapper _mapper)
{
    [HttpGet]
    public async Task<IEnumerable<UserCreatedDto>> GetAllUsersAsync()
    {
        IEnumerable<UserModel> usersModel = await _service.GetAllUsersAsync();
        IEnumerable<UserCreatedDto> usersDto = _mapper.Map<IEnumerable<UserCreatedDto>>(usersModel);
        return usersDto;
    }
}