using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class RolesMove
{
    [Required]
    public string Id { get; set; } = null!;

    [Required]
    public IEnumerable<string> NameRoles { get; set; } = null!;
}
