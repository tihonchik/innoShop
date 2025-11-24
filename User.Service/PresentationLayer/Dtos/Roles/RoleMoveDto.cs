using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Dtos.Roles;

public class RoleMove
{
    [Required]
    public string Id { get; set; } = null!;

    [Required]
    public string NameRole { get; set; } = null!;
}
