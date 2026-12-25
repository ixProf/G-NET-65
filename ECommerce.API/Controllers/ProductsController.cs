using ECommerce.API.Attributes;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ApiBaseController
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    // Get All Products
    [HttpGet]
    [RedisCache(90)]
    public async Task<ActionResult<PaginatedResult<ProductDto>>> GetProductsAsync([FromQuery] ProductQueryParameters parameters, CancellationToken ct = default)
    {
        var result = await _productService.GetAllProductsAsync(parameters, ct);
        return ToActionResult(result);
    }

    // Get Product By Id
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [Authorize]
    public async Task<ActionResult<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
    {
        return ToActionResult(await _productService.GetProductByIdAsync(id, ct));
    }

    // Get All Brands
    [HttpGet("brands")]
    public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetBrandsAsync(CancellationToken ct = default)
    {
        return ToActionResult(await _productService.GetAllBrandsAsync(ct));
    }

    // Get All Types
    [HttpGet("types")]
    public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetTypesAsync(CancellationToken ct = default)
    {
        return ToActionResult(await _productService.GetAllTypesAsync(ct));
    }
}