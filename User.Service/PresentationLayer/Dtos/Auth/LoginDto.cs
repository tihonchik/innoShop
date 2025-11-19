using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class LoginDto : EmailDto
{
    [Required]
    public string Password { get; set; } = null!;
}
