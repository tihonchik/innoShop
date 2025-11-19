using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class RolesMove
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public IEnumerable<string> NameRoles { get; set; } = null!;
}
