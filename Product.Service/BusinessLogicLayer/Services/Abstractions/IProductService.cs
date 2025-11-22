using Product.Service.DataAccessLayer.Entities;

namespace Product.Service.BusinessLogicLayer.Services;

public interface IProductService
{
    public Task<IEnumerable<ProductEntity>> GetAllProductsAsync();

    public Task<ProductEntity> GetProductByIdAsync(string id);

    public Task<ProductEntity> AddProductAsync(ProductEntity productEntity);

    public Task DeleteProductAsync(string id);

    public Task UpdateProductAsync(ProductEntity productEntity);

    public Task SoftDeleteProductAsync(string id);

    public Task RestoreProductAsync(string id);
}