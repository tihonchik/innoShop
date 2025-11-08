using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using User.Service.DataAccessLayer.Entities;

namespace InnoShop.User.Service.DataAccessLayer;

public class ApplicationDbContext : DbContext
{

    public DbSet<UserEntity> Users { get; set; } = null!;

    public ApplicationDbContext(DbContextOptions options) : base(options)
    {

    }
}