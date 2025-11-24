using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Dtos.Auth;

public class EmailDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

}
