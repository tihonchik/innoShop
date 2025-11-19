using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class UserCreatedWithIdDto
{
    [Required]
    public string Id { get; set; } = null!;

    [Required]
    public string UserName { get; set; } = null!;

    [Required]
    public string UserLastName { get; set; } = null!;

    [Required]
    public string Email { get; set; } = null!;

    [Required]
    public DateTime DateOfBirthday { get; set; }

}
