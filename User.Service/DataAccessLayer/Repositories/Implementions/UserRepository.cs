using InnoShop.User.Service.DataAccessLayer.Entities;
using InnoShop.User.Service.DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InnoShop.User.Service.DataAccessLayer.Repositories;

public class UserRepository(ApplicationDbContext _context) : IUserRepository
{
    public async Task<UserEntity> AddUser(UserEntity user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task DeleteUser(UserEntity user)
    {
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<UserEntity>> GetAllUsers()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<UserEntity?> GetUserById(int id)
    {
        return await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateUser(UserEntity userExisting, UserEntity userUpdated)
    {
        _context.Users.Entry(userExisting).CurrentValues.SetValues(userUpdated);
        await _context.SaveChangesAsync();
    }
}