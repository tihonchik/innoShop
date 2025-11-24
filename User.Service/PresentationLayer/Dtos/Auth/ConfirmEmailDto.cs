using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Dtos.Auth;

public class ConfirmEmailDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Code { get; set; } = null!;
}
