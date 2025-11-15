using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using User.Service.BusinessLogicLayer.Models;
using User.Service.BusinessLogicLayer.Services;
using User.Service.DataAccessLayer.Entities;
using User.Service.PresentationLayer.Dtos;

namespace User.Service.PresentationLayer.Controllers;

[Controller]
[Route("api/[controller]")]
public class AuthController(IMapper _mapper, UserManager<UserEntity> _userManager, IEmailSenderService _emailSender) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult> Register([FromBody] RegisterDto registerDto)
    {
        UserEntity userEntity = _mapper.Map<UserEntity>(registerDto);
        userEntity.UserName = userEntity.Email;

        IdentityResult result = await _userManager.CreateAsync(userEntity, registerDto.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);

        result = await _userManager.AddToRoleAsync(userEntity, Roles.User);
        if (!result.Succeeded) return BadRequest(result.Errors);

        await ResendConfirmEmailLink(new EmailDto() { Email = registerDto.Email });

        return Ok();
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult> Login([FromBody] LoginDto loginDto)
    {
        UserEntity? userEntity = await _userManager.FindByEmailAsync(loginDto.Email);
        if (userEntity is null) return Unauthorized();
        var result = await _userManager.CheckPasswordAsync(userEntity, loginDto.Password);

        if (!result) return Unauthorized();

        List<Claim> claims = await GetClaimsIdentity(userEntity);

        string jwt = JwtService.GenerateJwt(claims);

        return Ok(jwt);
    }

    [HttpGet("confirmEmail")]
    [AllowAnonymous]
    public async Task<ActionResult> ConfirmEmail([FromQuery] ConfirmEmailDto confirmEmailDto)
    {
        UserEntity? userEntity = await _userManager.FindByIdAsync(confirmEmailDto.Id);
        if (userEntity is null) return BadRequest();

        IdentityResult result = await _userManager.ConfirmEmailAsync(userEntity, confirmEmailDto.Code);
        if (!result.Succeeded) return BadRequest();

        return Ok();
    }

    [HttpPost("resendConfirmEmailLink")]
    [AllowAnonymous]
    public async Task<ActionResult> ResendConfirmEmailLink([FromBody] EmailDto emailDto)
    {
        UserEntity? userEntity = await _userManager.FindByEmailAsync(emailDto.Email);
        if (userEntity is null) return BadRequest();

        string confirmCode = await _userManager.GenerateEmailConfirmationTokenAsync(userEntity);

        var confirmLink = Url.Action("confirmEmail", "Auth", new { Id = userEntity.Id, code = confirmCode }, Request.Scheme);
        await _emailSender.SendEmailAsync(userEntity.Email!, userEntity.Email!, "Confrim email", $"Please config email. Use this link: {confirmLink}");

        return Ok();
    }

    [HttpPost("forgotPassword")]
    [Authorize]
    public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
    {
        UserEntity? userEntity = await _userManager.FindByEmailAsync(forgotPasswordDto.Email);
        if (userEntity is null) return BadRequest();

        string forgotCode = await _userManager.GeneratePasswordResetTokenAsync(userEntity);

        await _emailSender.SendEmailAsync(userEntity.Email!, userEntity.Email!, "Confrim email", $"Please use this code to reset password: {forgotCode}");

        return Ok();
    }

    [HttpPost("resetPassword")]
    [Authorize]
    public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
    {
        UserEntity? userEntity = await _userManager.FindByEmailAsync(resetPasswordDto.Email);
        if (userEntity is null) return BadRequest();

        IdentityResult result = await _userManager.ResetPasswordAsync(userEntity, resetPasswordDto.Code, resetPasswordDto.NewPassword);
        if (!result.Succeeded) return BadRequest();

        return Ok();
    }

    private async Task<List<Claim>> GetClaimsIdentity(UserEntity userEntity)
    {
        IList<string> roles = await _userManager.GetRolesAsync(userEntity);

        List<Claim> claims = new List<Claim>();
        claims.Add(new Claim(ClaimsIdentity.DefaultNameClaimType, userEntity.UserName ?? ""));
        foreach (string role in roles)
        {
            claims.Add(new Claim(ClaimsIdentity.DefaultRoleClaimType, role));
        }

        return claims;
    }

}