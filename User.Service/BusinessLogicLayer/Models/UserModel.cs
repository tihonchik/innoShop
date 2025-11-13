using System.ComponentModel.DataAnnotations;

namespace User.Service.BusinessLogicLayer.Models;

public class UserModel
{
    public string Id { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public string UserLastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime DateOfBirthday { get; set; }
}
