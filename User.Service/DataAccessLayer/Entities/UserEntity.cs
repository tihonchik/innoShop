using Microsoft.AspNetCore.Identity;

namespace DataAccessLayer.Entities;

public class UserEntity : IdentityUser
{
    public string? UserLastName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public bool SoftDelete { get; set; } = false;

}
