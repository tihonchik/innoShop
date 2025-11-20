using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class RoleMove
{
    [Required]
    public string Id { get; set; } = null!;

    [Required]
    public string NameRole { get; set; } = null!;
}
