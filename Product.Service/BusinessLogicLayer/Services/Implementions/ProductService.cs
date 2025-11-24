using BusinessLogicLayer.Services.Abstractions;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Abstractions;

namespace BusinessLogicLayer.Services.Implementions;

public class ProductService(IProductRepository _repository) : IProductService
{
    public async Task<ProductEntity> AddProductAsync(ProductEntity productEntity)
    {
        productEntity = await _repository.AddProductAsync(productEntity);
        return productEntity;
    }

    public async Task DeleteProductAsync(string id, string userId)
    {
        ProductEntity productEntity = await GetProductByIdAsync(id, userId);
        await _repository.DeleteProductAsync(productEntity);
    }

    public async Task<IEnumerable<ProductEntity>> GetAllProductsAsync(string userId)
    {
        return await _repository.GetAllProductsAsync(userId);
    }

    public async Task<ProductEntity> GetProductByIdAsync(string id, string userId)
    {
        return await _repository.GetProductByIdAsync(id, userId) ?? throw new KeyNotFoundException();
    }

    public async Task RestoreAllProductsAsync(string userId)
    {
        IEnumerable<ProductEntity> existingProductsEntity = await _repository.GetProductsByUserIdIgnoreQueryFiltersAsync(userId);
        foreach (ProductEntity existingProductEntity in existingProductsEntity)
        {
            if (!existingProductEntity.SoftDelete) throw new ArgumentException();

            ProductEntity updatedProductEntity = existingProductEntity.Clone();
            updatedProductEntity.SoftDelete = false;
            await _repository.UpdateProductAsync(updatedProductEntity, existingProductEntity);
        }
    }

    public async Task SoftDeleteAllProductsAsync(string userId)
    {
        IEnumerable<ProductEntity> existingProductsEntity = await _repository.GetProductsByUserIdIgnoreQueryFiltersAsync(userId);

        foreach (ProductEntity existingProductEntity in existingProductsEntity)
        {
            if (existingProductEntity.SoftDelete) throw new ArgumentException();

            ProductEntity updatedProductEntity = existingProductEntity.Clone();
            updatedProductEntity.SoftDelete = true;
            await _repository.UpdateProductAsync(updatedProductEntity, existingProductEntity);
        }
    }

    public async Task UpdateProductAsync(ProductEntity updatedproductEntity, string userId)
    {
        ProductEntity existingProductEntityawait = await GetProductByIdAsync(updatedproductEntity.Id, userId);
        await _repository.UpdateProductAsync(updatedproductEntity, existingProductEntityawait);
    }
}