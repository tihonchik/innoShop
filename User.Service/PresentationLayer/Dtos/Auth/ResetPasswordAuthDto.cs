using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Dtos.Auth;

public class ResetPasswordAuthDto
{
    [Required]
    public string NewPassword { get; set; } = null!;

    [Required]
    public string Code { get; set; } = null!;
}
