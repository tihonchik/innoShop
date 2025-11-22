using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Product.Service.BusinessLogicLayer.Services;
using Product.Service.DataAccessLayer.Entities;
using Product.Service.PresentationLayer.Dtos;

namespace Product.Service.PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(IProductService _productService, IMapper _mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> GetAllProducts()
    {
        IEnumerable<ProductEntity> productsEntity = await _productService.GetAllProductsAsync();
        IEnumerable<ProductCreatedDto> productsCreatedDto = _mapper.Map<IEnumerable<ProductCreatedDto>>(productsEntity);
        return Ok(productsCreatedDto);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> GetProductById([FromRoute] string id)
    {
        ProductEntity productEntity = await _productService.GetProductByIdAsync(id);
        ProductCreatedDto productCreatedDto = _mapper.Map<ProductCreatedDto>(productEntity);
        return Ok(productCreatedDto);
    }

    [HttpPost]
    public async Task<ActionResult> AddProduct([FromBody] ProductCreatingDto productCreatingDto)
    {
        ProductEntity productEntity = _mapper.Map<ProductEntity>(productCreatingDto);
        productEntity = await _productService.AddProductAsync(productEntity);
        ProductCreatedDto productCreatedDto = _mapper.Map<ProductCreatedDto>(productEntity);
        return Created(nameof(GetProductById) + $"/{productEntity.Id}", productEntity);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProductAsync(string id)
    {
        await _productService.DeleteProductAsync(id);
        return Ok();
    }

    [HttpPut]
    public async Task<ActionResult> UpdateProductAsync([FromBody] ProductCreatedDto productCreatedDto)
    {
        ProductEntity productEntity = _mapper.Map<ProductEntity>(productCreatedDto);
        await _productService.UpdateProductAsync(productEntity);
        return Ok();
    }

    [HttpDelete("softDelete/{id}")]
    public async Task<ActionResult> SoftDeleteProductAsync(string id)
    {
        await _productService.SoftDeleteProductAsync(id);
        return Ok();
    }

    [HttpPatch("restore/{id}")]
    public async Task<ActionResult> RestoreProductAsync(string id)
    {
        await _productService.RestoreProductAsync(id);
        return Ok();
    }
}