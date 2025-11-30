using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BusinessLogicLayer.Options;
using DataAccessLayer.Entities;
using PresentationLayer.Attributes;
using BusinessLogicLayer.Services.Abstractions;
using PresentationLayer.Dtos.Auth;
using System.Security.Claims;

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

        await ResendConfirmEmailLinkAuthAsync(userEntity.Id);

        return Ok();
    }

    [HttpGet("login")]
    [AllowAnonymousOnly]
    public async Task<ActionResult> LoginAsync([FromQuery] LoginDto loginDto)
    {
        string jwt = await _authService.LoginAsync(loginDto.Email, loginDto.Password);

        return Ok(jwt);
    }

    [HttpPatch("confirmEmail")]
    public async Task<ActionResult> ConfirmEmailAsync([FromBody] ConfirmEmailDto confirmEmailDto)
    {
        IdentityResult result = await _authService.ConfirmEmailAsync(confirmEmailDto.Email, confirmEmailDto.Code);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpGet("resendConfirmEmailLink")]
    [Authorize(Roles = $"{Roles.User}, {Roles.Admin}")]
    public async Task<ActionResult> ResendConfirmEmailLinkAuthAsync(string? userId)
    {
        userId = userId is null ? GetUserId() : userId;
        (string code, string email) = await _authService.GetCodeConfirmEmailAuthAsync(userId);

        string codeCoded = Uri.EscapeDataString(code);
        string emailCoded = Uri.EscapeDataString(email);

        string confirmLink = Url.Action("confirmEmail", "Auth", new { Email = email, Code = code }, Request.Scheme)!;
        confirmLink = $"http://127.0.0.1:5500/confirmEmail.html?Email={emailCoded}&Code={codeCoded}";
        await _emailSender.SendEmailAsync(email, email, "Confrim email", $"Please config email. Use this link: {confirmLink}");

        return Ok();
    }

    [HttpGet("forgotPassword")]
    public async Task<ActionResult> ForgotPasswordAsync([FromQuery] ForgotPasswordDto forgotPasswordDto)
    {
        string forgotCode = await _authService.ForgotPasswordAsync(forgotPasswordDto.Email);

        await _emailSender.SendEmailAsync(forgotPasswordDto.Email, forgotPasswordDto.Email, "Confrim email", $"Please use this code to reset password: {forgotCode}");

        return Ok();
    }

    [HttpGet("forgotPasswordAuth")]
    [Authorize(Roles = $"{Roles.User}, {Roles.Admin}")]
    public async Task<ActionResult> ForgotPasswordAuthAsync()
    {
        string userId = GetUserId();
        (string forgotCode, string email) = await _authService.ForgotPasswordAuthAsync(userId);

        await _emailSender.SendEmailAsync(email, email, "Confrim email", $"Please use this code to reset password: {forgotCode}");

        return Ok();
    }

    [HttpPatch("resetPassword")]
    public async Task<ActionResult> ResetPasswordAsync([FromBody] ResetPasswordDto resetPasswordDto)
    {
        IdentityResult result = await _authService.ResetPasswordAsync(resetPasswordDto.Email, resetPasswordDto.NewPassword, resetPasswordDto.Code);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpPatch("resetPasswordAuth")]
    [Authorize(Roles = $"{Roles.User}, {Roles.Admin}")]
    public async Task<ActionResult> ResetPasswordAuthAsync([FromBody] ResetPasswordAuthDto resetPasswordAuthDto)
    {
        string userId = GetUserId();
        IdentityResult result = await _authService.ResetPasswordAuthAsync(userId, resetPasswordAuthDto.NewPassword, resetPasswordAuthDto.Code);
        if (!result.Succeeded) return BadRequest(result.Errors);

        return Ok();
    }

    [HttpGet("check")]
    [Authorize(Roles = $"{Roles.User}, {Roles.Admin}")]
    public async Task<ActionResult> Check()
    {
        return Ok();
    }

    [HttpGet("checkEmailConfirmanion")]
    [Authorize(Roles = $"{Roles.User}, {Roles.Admin}")]
    public async Task<ActionResult> CheckEmailConfirmation()
    {
        string userId = GetUserId();
        bool result = await _authService.CheckEmailConfirmation(userId);
        if (result) return Forbid();
        return Ok();
    }

    private string GetUserId()
    {
        string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException();
        return userId;
    }
}