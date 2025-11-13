using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class RegisterDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
