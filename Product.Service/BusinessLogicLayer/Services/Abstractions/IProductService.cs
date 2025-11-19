using Product.Service.BusinessLogicLayer.Entities;

namespace Product.Service.BusinessLogicLayer.Repositories;

public interface IProductService
{
    public Task<IEnumerable<ProductModel>> GetAllProducts();

    public Task<ProductModel> GetProductById(string id);

    public Task<ProductModel> AddProduct(ProductModel productModel);

    public Task DeleteProduct(ProductModel productModel);

    public Task UpdateProduct(ProductModel UpdatedproductModel);
}