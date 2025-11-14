using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class ForgotPasswordDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

}
