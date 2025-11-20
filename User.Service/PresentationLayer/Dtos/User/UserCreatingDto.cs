using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class UserCreatingDto()
{
    [Required]
    public string UserName { get; set; } = null!;

    [Required]
    public string UserLastName { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public DateTime DateOfBirthday { get; set; }

}
