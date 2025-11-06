namespace InnoShop.User.Service.DataAccessLayer.Entities;

public class UserEntity
{
    public int Id;

    public string FirstName = null!;

    public string LastName = null!;

    public string Email = null!;

    public string Role = null!;

    public DateTime DateOfBirthday;

}
