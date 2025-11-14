using System.ComponentModel.DataAnnotations;

namespace User.Service.PresentationLayer.Dtos;

public class ConfirmEmailDto
{
    [Required]
    public string Id { get; set; } = null!;

    [Required]
    public string Code { get; set; } = null!;
}
