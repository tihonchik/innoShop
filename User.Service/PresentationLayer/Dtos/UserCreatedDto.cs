using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class UserCreatedDto
{
    [Required]
    public int Id;

    [Required]
    public string FirstName = null!;

    [Required]
    public string LastName = null!;

    [Required]
    public string Email = null!;

    [Required]
    public string Role = null!;

    [Required]
    public DateTime DateOfBirthday;

}
