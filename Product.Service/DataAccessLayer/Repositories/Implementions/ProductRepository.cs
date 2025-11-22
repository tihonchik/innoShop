using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Product.Service.DataAccessLayer.Entities;

namespace Product.Service.DataAccessLayer.Repositories;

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

    public async Task<IEnumerable<ProductEntity>> GetAllProductsAsync()
    {
        return await _context.Products.ToArrayAsync();
    }

    public async Task<ProductEntity?> GetProductByIdAsync(string id)
    {
        return await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<ProductEntity?> GetProductByIdIgnoreQueryFiltersAsync(string id)
    {
        return await _context.Products.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateProductAsync(ProductEntity updatedproduct, ProductEntity existingProduct)
    {
        _context.Products.Entry(existingProduct).CurrentValues.SetValues(updatedproduct);
        await _context.SaveChangesAsync();
    }
}