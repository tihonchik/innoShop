namespace User.Service.DataAccessLayer.Entities;

public class UserEntity
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Role { get; set; } = null!;

    public DateTime DateOfBirthday { get; set; }

}
