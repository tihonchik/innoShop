using Microsoft.EntityFrameworkCore;
using Product.Service.DataAccessLayer.Entities;

namespace Product.Service.DataAccessLayer.Repositories;

public class ProductRepository(ApplicationDbContext _context) : IProductRepository
{
    public async Task<ProductEntity> AddProduct(ProductEntity product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task DeleteProduct(ProductEntity product)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<ProductEntity>> GetAllProducts()
    {
        return await _context.Products.ToArrayAsync();
    }

    public async Task<ProductEntity?> GetProductById(string id)
    {
        return await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task UpdateProduct(ProductEntity Updatedproduct, ProductEntity ExistingProduct)
    {
        _context.Products.Entry(ExistingProduct).CurrentValues.SetValues(Updatedproduct);
        await _context.SaveChangesAsync();
    }
}