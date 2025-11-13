using User.Service.DataAccessLayer.Entities;

namespace User.Service.DataAccessLayer.Repositories;

public interface IUserRepository
{
    public Task<IEnumerable<UserEntity>> GetAllUsersAsync();

    public Task<UserEntity?> GetUserByIdAsync(string id);

    public Task<UserEntity> AddUserAsync(UserEntity user);

    public Task UpdateUserAsync(UserEntity userExisting, UserEntity userUpdated);

    public Task DeleteUserAsync(UserEntity user);
}