using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Entities;

namespace DataAccessLayer.AppDbContext;

public class ApplicationDbContext(DbContextOptions options) : IdentityDbContext<UserEntity>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<UserEntity>().HasQueryFilter(u => !u.SoftDelete);
    }

}