using Product.Service.DataAccessLayer.Entities;

namespace Product.Service.DataAccessLayer.Repositories;

public interface IProductRepository
{
    public Task<IEnumerable<ProductEntity>> GetAllProducts();

    public Task<ProductEntity?> GetProductById(string id);

    public Task<ProductEntity> AddProduct(ProductEntity product);

    public Task DeleteProduct(ProductEntity product);

    public Task UpdateProduct(ProductEntity Updatedproduct, ProductEntity ExistingProduct);
}