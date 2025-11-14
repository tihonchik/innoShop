using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class RoleMove
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string NameRole { get; set; } = null!;
}
