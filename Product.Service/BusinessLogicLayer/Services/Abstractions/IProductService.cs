using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Services.Abstractions;

public interface IProductService
{
    public Task<IEnumerable<ProductEntity>> GetAllProductsAsync(string userId);

    public Task<ProductEntity> GetProductByIdAsync(string id, string userId);

    public Task<ProductEntity> AddProductAsync(ProductEntity productEntity);

    public Task DeleteProductAsync(string id, string userId);

    public Task UpdateProductAsync(ProductEntity productEntity, string userId);

    public Task SoftDeleteAllProductsAsync(string userId);

    public Task RestoreAllProductsAsync(string userId);
}