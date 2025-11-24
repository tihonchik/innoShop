using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Dtos;

public class UserCreatedWithIdDto : UserCreatingDto
{
    [Required]
    public string Id { get; set; } = null!;
}
