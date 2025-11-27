using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BusinessLogicLayer.Options;
using DataAccessLayer.Entities;
using PresentationLayer.Attributes;
using BusinessLogicLayer.Services.Abstractions;
using PresentationLayer.Dtos.Auth;

namespace PresentationLayer.Controllers;

[Controller]
[Route("api/[controller]")]
public class AuthController(IMapper _mapper, IEmailSenderService _emailSender, IAuthService _authService) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymousOnly]
    public async Task<ActionResult> RegisterAsync([FromBody] RegisterDto registerDto)
    {
        UserEntity userEntity = _mapper.Map<UserEntity>(registerDto);
        userEntity.UserName = userEntity.Email;

        IdentityResult result = await _authService.RegisterAsync(userEntity, registerDto.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);

        await ResendConfirmEmailLinkAsync(registerDto.Email);

        return Ok();
    }

    [HttpPost("login")]
    [AllowAnonymousOnly]
    public async Task<ActionResult> LoginAsync([FromBody] LoginDto loginDto)
    {
        string jwt = await _authService.LoginAsync(loginDto.Email, loginDto.Password);

        return Ok(jwt);
    }

    [HttpGet("confirmEmail")]
    public async Task<ActionResult> ConfirmEmailAsync([FromQuery] ConfirmEmailDto confirmEmailDto)
    {
        IdentityResult result = await _authService.ConfirmEmailAsync(confirmEmailDto.Email, confirmEmailDto.Code);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpGet("resendConfirmEmailLink")]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult> ResendConfirmEmailLinkAsync([FromQuery] string email)
    {
        string code = await _authService.GetCodeConfirmEmailAsync(email);

        string confirmLink = Url.Action("confirmEmail", "Auth", new { Email = email, Code = code }, Request.Scheme)!;
        await _emailSender.SendEmailAsync(email, email, "Confrim email", $"Please config email. Use this link: {confirmLink}");

        return Ok();
    }

    [HttpPost("forgotPassword")]
    public async Task<ActionResult> ForgotPasswordAsync([FromBody] ForgotPasswordDto forgotPasswordDto)
    {
        string forgotCode = await _authService.ForgotPasswordAsync(forgotPasswordDto.Email);

        await _emailSender.SendEmailAsync(forgotPasswordDto.Email, forgotPasswordDto.Email, "Confrim email", $"Please use this code to reset password: {forgotCode}");

        return Ok();
    }

    [HttpPatch("resetPassword")]
    public async Task<ActionResult> ResetPasswordAsync([FromBody] ResetPasswordDto resetPasswordDto)
    {
        IdentityResult result = await _authService.ResetPasswordAsync(resetPasswordDto.Email, resetPasswordDto.NewPassword, resetPasswordDto.Code);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpGet("check")]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult> Check()
    {
        return Ok();
    }
}