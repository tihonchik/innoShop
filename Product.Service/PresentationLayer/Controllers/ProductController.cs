using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Product.Service.BusinessLogicLayer.Options;
using Product.Service.BusinessLogicLayer.Services;
using Product.Service.DataAccessLayer.Entities;
using Product.Service.PresentationLayer.Dtos;

namespace Product.Service.PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(IProductService _productService, IMapper _mapper) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult> GetAllProducts()
    {
        string userId = GetUserId();
        IEnumerable<ProductEntity> productsEntity = await _productService.GetAllProductsAsync(userId);
        IEnumerable<ProductCreatedDto> productsCreatedDto = _mapper.Map<IEnumerable<ProductCreatedDto>>(productsEntity);
        return Ok(productsCreatedDto);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult> GetProductById([FromRoute] string id)
    {
        string userId = GetUserId();
        ProductEntity productEntity = await _productService.GetProductByIdAsync(id, userId);
        ProductCreatedDto productCreatedDto = _mapper.Map<ProductCreatedDto>(productEntity);
        return Ok(productCreatedDto);
    }

    [HttpPost]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult> AddProduct([FromBody] ProductCreatingDto productCreatingDto)
    {
        ProductEntity productEntity = _mapper.Map<ProductEntity>(productCreatingDto);
        string userId = GetUserId();
        productEntity.UserId = userId;
        productEntity = await _productService.AddProductAsync(productEntity);
        ProductCreatedDto productCreatedDto = _mapper.Map<ProductCreatedDto>(productEntity);
        // return Created(nameof(GetProductById) + $"/{productEntity.Id}", productEntity);
        return Ok(productEntity);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult> DeleteProductAsync(string id)
    {
        string userId = GetUserId();
        await _productService.DeleteProductAsync(id, userId);
        return Ok();
    }

    [HttpPut]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult> UpdateProductAsync([FromBody] ProductCreatedDto productCreatedDto)
    {
        string userId = GetUserId();
        ProductEntity productEntity = _mapper.Map<ProductEntity>(productCreatedDto);
        await _productService.UpdateProductAsync(productEntity, userId);
        return Ok();
    }

    [HttpDelete("softDelete/{id}")]
    [Authorize]
    public async Task<ActionResult> SoftDeleteProductAsync(string id)
    {
        string userId = GetUserId();
        await _productService.SoftDeleteProductAsync(id, userId);
        return Ok();
    }

    [HttpPatch("restore/{id}")]
    [Authorize]
    public async Task<ActionResult> RestoreProductAsync(string id)
    {
        string userId = GetUserId();
        await _productService.RestoreProductAsync(id, userId);
        return Ok();
    }

    private string GetUserId()
    {
        string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException();
        return userId;
    }
}