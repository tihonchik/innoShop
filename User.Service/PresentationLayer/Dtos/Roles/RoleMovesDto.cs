using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Dtos.Roles;

public class RolesMove
{
    [Required]
    public string Id { get; set; } = null!;

    [Required]
    public IEnumerable<string> NameRoles { get; set; } = null!;
}
