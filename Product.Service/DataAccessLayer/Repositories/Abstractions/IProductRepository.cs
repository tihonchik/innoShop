using Product.Service.DataAccessLayer.Entities;

namespace Product.Service.DataAccessLayer.Repositories;

public interface IProductRepository
{
    public Task<IEnumerable<ProductEntity>> GetAllProductsAsync();

    public Task<ProductEntity?> GetProductByIdAsync(string id);

    public Task<ProductEntity?> GetProductByIdIgnoreQueryFiltersAsync(string id);

    public Task<ProductEntity> AddProductAsync(ProductEntity product);

    public Task DeleteProductAsync(ProductEntity product);

    public Task UpdateProductAsync(ProductEntity updatedproduct, ProductEntity existingProduct);

}