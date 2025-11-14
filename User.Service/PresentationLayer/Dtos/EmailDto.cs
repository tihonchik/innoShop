using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class EmailDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

}
