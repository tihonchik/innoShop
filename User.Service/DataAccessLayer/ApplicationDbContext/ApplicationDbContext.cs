using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using InnoShop.User.Service.DataAccessLayer.Entities;

namespace InnoShop.User.Service.DataAccessLayer;

public class ApplicationDbContext : DbContext
{

    public DbSet<UserEntity> Users = null!;

    public ApplicationDbContext(DbContextOptions options) : base(options)
    {

    }
}