using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class ResetPasswordDto : EmailDto
{
    [Required]
    public string NewPassword { get; set; } = null!;

    [Required]
    public string Code { get; set; } = null!;
}
