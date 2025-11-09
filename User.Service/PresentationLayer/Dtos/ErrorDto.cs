using System.ComponentModel.DataAnnotations;
using System.Net;

namespace User.Service.PresentationLayer.Dtos;

public class ErrorDto
{
    [Required]
    public HttpStatusCode StatusCode { get; set; }

    [Required]
    public string Message { get; set; } = null!;

}
