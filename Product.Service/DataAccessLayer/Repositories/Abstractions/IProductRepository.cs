using DataAccessLayer.Entities;

namespace DataAccessLayer.Repositories.Abstractions;

public interface IProductRepository
{
    public Task<IEnumerable<ProductEntity>> GetAllProductsAsync(string userId);

    public Task<ProductEntity?> GetProductByIdAsync(string id, string userId);

    public Task<IEnumerable<ProductEntity>> GetProductsByUserIdIgnoreQueryFiltersAsync(string userId);

    public Task<ProductEntity> AddProductAsync(ProductEntity product);

    public Task DeleteProductAsync(ProductEntity product);

    public Task UpdateProductAsync(ProductEntity updatedproduct, ProductEntity existingProduct);

}