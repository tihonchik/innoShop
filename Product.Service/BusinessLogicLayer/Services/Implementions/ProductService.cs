using AutoMapper;
using Product.Service.BusinessLogicLayer.Entities;
using Product.Service.DataAccessLayer.Entities;
using Product.Service.DataAccessLayer.Repositories;

namespace Product.Service.BusinessLogicLayer.Repositories;

public class ProductService(IProductRepository _repository, IMapper _mapper) : IProductService
{
    public async Task<ProductModel> AddProduct(ProductModel productModel)
    {
        ProductEntity productEntity = _mapper.Map<ProductEntity>(productModel);
        productEntity = await _repository.AddProduct(productEntity);
        productModel = _mapper.Map<ProductModel>(productEntity);
        return productModel;
    }

    public async Task DeleteProduct(ProductModel productModel)
    {
        ProductEntity productEntity = _mapper.Map<ProductEntity>(productModel);
        await _repository.DeleteProduct(productEntity);
    }

    public Task<IEnumerable<ProductModel>> GetAllProducts()
    {
        throw new NotImplementedException();
    }

    public Task<ProductModel> GetProductById(string id)
    {
        throw new NotImplementedException();
    }

    public Task UpdateProduct(ProductModel UpdatedproductModel)
    {
        throw new NotImplementedException();
    }
}