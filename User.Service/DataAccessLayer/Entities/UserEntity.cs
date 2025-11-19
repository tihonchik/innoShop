using Microsoft.AspNetCore.Identity;

namespace User.Service.DataAccessLayer.Entities;

public class UserEntity : IdentityUser
{
    public string? UserLastName { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public bool SoftDelete { get; set; } = false;

}
