using Microsoft.EntityFrameworkCore;
using Product.Service.DataAccessLayer.Entities;

namespace Product.Service.DataAccessLayer;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<ProductEntity> Products { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProductEntity>().HasQueryFilter(p => !p.SoftDelete);
    }
}