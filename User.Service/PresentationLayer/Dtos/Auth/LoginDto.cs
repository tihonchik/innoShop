using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Dtos.Auth;

public class LoginDto : EmailDto
{
    [Required]
    public string Password { get; set; } = null!;
}
