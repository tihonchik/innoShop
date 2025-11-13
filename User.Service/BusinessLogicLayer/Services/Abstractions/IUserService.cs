using User.Service.BusinessLogicLayer.Models;

namespace User.Service.BusinessLogicLayer.Services;

public interface IUserService
{
    public Task<IEnumerable<UserModel>> GetAllUsersAsync();

    public Task<UserModel> GetUserByIdAsync(string id);

    public Task<UserModel> AddUserAsync(UserModel userModel);

    public Task UpdateUserAsync(UserModel userUpdated);

    public Task DeleteUserAsync(string id);
}