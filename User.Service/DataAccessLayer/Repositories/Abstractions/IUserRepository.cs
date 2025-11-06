using InnoShop.User.Service.DataAccessLayer.Entities;

namespace InnoShop.User.Service.DataAccessLayer.Repositories;

public interface IUserRepository
{
    public Task<IEnumerable<UserEntity>> GetAllUsers();

    public Task<UserEntity?> GetUserById(int id);

    public Task<UserEntity> AddUser(UserEntity user);

    public Task UpdateUser(UserEntity userExisting, UserEntity userUpdated);

    public Task DeleteUser(UserEntity user);
}