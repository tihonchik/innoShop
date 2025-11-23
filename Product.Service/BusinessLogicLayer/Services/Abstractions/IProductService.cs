using Product.Service.DataAccessLayer.Entities;

namespace Product.Service.BusinessLogicLayer.Services;

public interface IProductService
{
    public Task<IEnumerable<ProductEntity>> GetAllProductsAsync(string userId);

    public Task<ProductEntity> GetProductByIdAsync(string id, string userId);

    public Task<ProductEntity> AddProductAsync(ProductEntity productEntity);

    public Task DeleteProductAsync(string id, string userId);

    public Task UpdateProductAsync(ProductEntity productEntity, string userId);

    public Task SoftDeleteProductAsync(string id, string userId);

    public Task RestoreProductAsync(string id, string userId);
}