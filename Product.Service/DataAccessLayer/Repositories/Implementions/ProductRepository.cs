using DataAccessLayer.AppDbContext;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.Implementions;

public class ProductRepository(ApplicationDbContext _context) : IProductRepository
{
    public async Task<ProductEntity> AddProductAsync(ProductEntity product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task DeleteProductAsync(ProductEntity product)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<ProductEntity>> GetAllProductsAsync(string userId)
    {
        return await _context.Products.Where(x => x.UserId == userId).ToArrayAsync();
    }

    public async Task<ProductEntity?> GetProductByIdAsync(string id, string userId)
    {
        return await _context.Products.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
    }

    public async Task<IEnumerable<ProductEntity>> GetProductsByUserIdIgnoreQueryFiltersAsync(string userId)
    {
        return await _context.Products.IgnoreQueryFilters().Where(x => x.UserId == userId).ToListAsync();
    }

    public async Task UpdateProductAsync(ProductEntity updatedproduct, ProductEntity existingProduct)
    {
        _context.Products.Entry(existingProduct).CurrentValues.SetValues(updatedproduct);
        await _context.SaveChangesAsync();
    }
}