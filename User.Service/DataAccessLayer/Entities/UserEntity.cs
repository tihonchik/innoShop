using Microsoft.AspNetCore.Identity;

namespace User.Service.DataAccessLayer.Entities;

public class UserEntity : IdentityUser
{
    public string? UserLastName { get; set; }

    public DateTime? DateOfBirthday { get; set; }

    public bool SoftDelete { get; set; } = false;

}
