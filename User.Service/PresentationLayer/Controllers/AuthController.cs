using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using User.Service.BusinessLogicLayer.Models;
using User.Service.BusinessLogicLayer.Services;
using User.Service.DataAccessLayer.Entities;
using User.Service.PresentationLayer.Dtos;

namespace User.Service.PresentationLayer.Controllers;

[Controller]
[Route("api/[controller]")]
public class AuthController(IMapper _mapper, UserManager<UserEntity> _userManager) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult> Register([FromBody] RegisterDto registerDto)
    {
        UserEntity userEntity = _mapper.Map<UserEntity>(registerDto);
        userEntity.UserName = userEntity.Email;

        IdentityResult result = await _userManager.CreateAsync(userEntity, registerDto.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);

        result = await _userManager.AddToRoleAsync(userEntity, Roles.User);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<AccessTokenResponse>> login([FromBody] LoginDto loginDto)
    {
        UserEntity? userEntity = await _userManager.FindByEmailAsync(loginDto.Email);
        if (userEntity is null) return Unauthorized();
        var result = await _userManager.CheckPasswordAsync(userEntity, loginDto.Password);

        if (!result) return Unauthorized();

        ClaimsIdentity claims = await GetClaimsIdentity(userEntity);

        string jwt = JwtService.GenerateJwt(claims.Claims);

        return Ok(jwt);
    }

    private async Task<ClaimsIdentity> GetClaimsIdentity(UserEntity userEntity)
    {
        IList<string> roles = await _userManager.GetRolesAsync(userEntity);

        List<Claim> claims = new List<Claim>();
        claims.Add(new Claim(ClaimsIdentity.DefaultNameClaimType, userEntity.UserName ?? ""));
        foreach (string role in roles)
        {
            claims.Add(new Claim(ClaimsIdentity.DefaultRoleClaimType, role));
        }

        ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, "Token", ClaimsIdentity.DefaultNameClaimType, ClaimsIdentity.DefaultRoleClaimType);
        return claimsIdentity;
    }

    private async Task SendConfirmEmailCode()
    {

    }
}