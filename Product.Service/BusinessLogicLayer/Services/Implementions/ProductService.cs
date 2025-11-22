using Product.Service.DataAccessLayer.Entities;
using Product.Service.DataAccessLayer.Repositories;

namespace Product.Service.BusinessLogicLayer.Services;

public class ProductService(IProductRepository _repository) : IProductService
{
    public async Task<ProductEntity> AddProductAsync(ProductEntity productEntity)
    {
        productEntity = await _repository.AddProductAsync(productEntity);
        return productEntity;
    }

    public async Task DeleteProductAsync(string id)
    {
        ProductEntity productEntity = await GetProductByIdAsync(id);
        await _repository.DeleteProductAsync(productEntity);
    }

    public async Task<IEnumerable<ProductEntity>> GetAllProductsAsync()
    {
        return await _repository.GetAllProductsAsync();
    }

    public async Task<ProductEntity> GetProductByIdAsync(string id)
    {
        return await _repository.GetProductByIdAsync(id) ?? throw new KeyNotFoundException();
    }

    public async Task RestoreProductAsync(string id)
    {
        ProductEntity existingProductEntity = await _repository.GetProductByIdIgnoreQueryFiltersAsync(id) ?? throw new KeyNotFoundException();
        if (!existingProductEntity.SoftDelete) throw new ArgumentException();

        ProductEntity updatedProductEntity = existingProductEntity.Clone();
        updatedProductEntity.SoftDelete = false;
        await _repository.UpdateProductAsync(updatedProductEntity, existingProductEntity);

    }

    public async Task SoftDeleteProductAsync(string id)
    {
        ProductEntity existingProductEntity = await _repository.GetProductByIdIgnoreQueryFiltersAsync(id) ?? throw new KeyNotFoundException();
        if (existingProductEntity.SoftDelete) throw new ArgumentException();

        ProductEntity updatedProductEntity = existingProductEntity.Clone();
        updatedProductEntity.SoftDelete = true;
        await _repository.UpdateProductAsync(updatedProductEntity, existingProductEntity);
    }

    public async Task UpdateProductAsync(ProductEntity updatedproductEntity)
    {
        ProductEntity existingProductEntityawait = await GetProductByIdAsync(updatedproductEntity.Id);
        await _repository.UpdateProductAsync(updatedproductEntity, existingProductEntityawait);
    }
}