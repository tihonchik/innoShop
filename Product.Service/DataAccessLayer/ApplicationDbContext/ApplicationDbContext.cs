using Microsoft.EntityFrameworkCore;
using Product.Service.DataAccessLayer.Entities;

namespace Product.Service.DataAccessLayer;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<ProductEntity> Products { get; set; }
}