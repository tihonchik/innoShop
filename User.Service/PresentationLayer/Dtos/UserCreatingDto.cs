using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class UserCreatingDto
{
    [Required]
    public string FirstName { get; set; } = null!;

    [Required]
    public string LastName { get; set; } = null!;

    [Required]
    public string Email { get; set; } = null!;

    [Required]
    public string Role { get; set; } = null!;

    [Required]
    public DateTime DateOfBirthday { get; set; }

}
