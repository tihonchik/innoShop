using AutoMapper;
using User.Service.BusinessLogicLayer.Models;
using User.Service.DataAccessLayer.Entities;
using User.Service.DataAccessLayer.Repositories;

namespace User.Service.BusinessLogicLayer.Services;

public class UserService(IUserRepository _repositoty, IMapper _mapper) : IUserService
{
    public async Task<UserModel> AddUserAsync(UserModel userModel)
    {
        UserEntity userEntity = _mapper.Map<UserEntity>(userModel);
        userEntity = await _repositoty.AddUserAsync(userEntity);
        userModel = _mapper.Map<UserModel>(userEntity);
        return userModel;
    }

    public async Task DeleteUserAsync(string id)
    {
        UserEntity userEntity = await _repositoty.GetUserByIdAsync(id) ?? throw new KeyNotFoundException();
        await _repositoty.DeleteUserAsync(userEntity);
    }

    public async Task<IEnumerable<UserModel>> GetAllUsersAsync()
    {
        IEnumerable<UserEntity> usersEntity = await _repositoty.GetAllUsersAsync();
        IEnumerable<UserModel> usersModel = _mapper.Map<IEnumerable<UserModel>>(usersEntity);
        return usersModel;
    }

    public async Task<UserModel> GetUserByIdAsync(string id)
    {
        UserEntity userEntity = await _repositoty.GetUserByIdAsync(id) ?? throw new KeyNotFoundException();
        UserModel userModel = _mapper.Map<UserModel>(userEntity);
        return userModel;
    }

    public async Task UpdateUserAsync(UserModel userUpdatedModel)
    {
        UserEntity userExisting = await _repositoty.GetUserByIdAsync(userUpdatedModel.Id) ?? throw new KeyNotFoundException();
        UserEntity userUpdatedEntity = _mapper.Map<UserEntity>(userUpdatedModel);
        await _repositoty.UpdateUserAsync(userExisting, userUpdatedEntity);
    }
}