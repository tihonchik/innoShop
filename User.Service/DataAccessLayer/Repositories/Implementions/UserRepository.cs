using User.Service.DataAccessLayer.Entities;
using User.Service.DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InnoShop.User.Service.DataAccessLayer.Repositories;

public class UserRepository(ApplicationDbContext _context) : IUserRepository
{
    public async Task<UserEntity> AddUserAsync(UserEntity user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task DeleteUserAsync(UserEntity user)
    {
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<UserEntity>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<UserEntity?> GetUserByIdAsync(int id)
    {
        return await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateUserAsync(UserEntity userExisting, UserEntity userUpdated)
    {
        _context.Users.Entry(userExisting).CurrentValues.SetValues(userUpdated);
        await _context.SaveChangesAsync();
    }
}