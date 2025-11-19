using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using User.Service.DataAccessLayer.Entities;

namespace User.Service.DataAccessLayer;

public class ApplicationDbContext(DbContextOptions options) : IdentityDbContext<UserEntity>(options)
{
}