using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using User.Service.DataAccessLayer.Entities;

namespace User.Service.DataAccessLayer;

public class ApplicationDbContext : IdentityDbContext<UserEntity>
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {

    }
}