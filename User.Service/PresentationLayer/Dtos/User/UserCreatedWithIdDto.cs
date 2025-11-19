using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class UserCreatedWithIdDto : UserCreatingDto
{
    [Required]
    public string Id { get; set; } = null!;
}
