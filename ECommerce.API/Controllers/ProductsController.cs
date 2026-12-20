using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    // Get All Products
    [HttpGet]
    public async Task<ActionResult<Result<IReadOnlyList<ProductDto>>>> GetProductsAsync(CancellationToken ct = default)
    {
        var result = await _productService.GetAllProductsAsync(ct);
        return Ok(result);
    }

    // Get Product By Id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Result<ProductDto>>> GetProductByIdAsync(int id, CancellationToken ct = default)
    {
        var result = await _productService.GetProductByIdAsync(id, ct);
        return Ok(result);
    }

    // Get All Brands
    [HttpGet("brands")]
    public async Task<ActionResult<Result<IReadOnlyList<BrandDto>>>> GetBrandsAsync(CancellationToken ct = default)
    {
        return Ok(await _productService.GetAllBrandsAsync(ct));
    }

    // Get All Types
    [HttpGet("types")]
    public async Task<ActionResult<Result<IReadOnlyList<TypeDto>>>> GetTypesAsync(CancellationToken ct = default)
    {
        return Ok(await _productService.GetAllTypesAsync(ct));
    }
}