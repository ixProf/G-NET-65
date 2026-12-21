using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Products;
using ECommerce.Domain.Entities.Products;

namespace ECommerce.Application.Contracts;

public interface IProductService
{
    Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default);
    Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParameters parameters, CancellationToken ct = default);
    Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(CancellationToken ct);
}