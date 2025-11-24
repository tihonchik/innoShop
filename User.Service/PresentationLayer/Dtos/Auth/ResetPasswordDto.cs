using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Dtos.Auth;

public class ResetPasswordDto : EmailDto
{
    [Required]
    public string NewPassword { get; set; } = null!;

    [Required]
    public string Code { get; set; } = null!;
}
