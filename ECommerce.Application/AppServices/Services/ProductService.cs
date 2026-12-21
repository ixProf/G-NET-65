using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Specifications;
using ECommerce.Domain.Entities.Contracts;
using ECommerce.Domain.Entities.Products;

namespace ECommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParameters parameters, CancellationToken ct = default)
    {
        var specs = new ProductWithTypeAndBrandSpecs(parameters);
        var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(specs, ct);

        var countOfAllProducts = await _unitOfWork.GetRepository<Product, int>().CountAsync(new ProductCountSpecification(parameters), ct);

        var result = new PaginatedResult<ProductDto>(
            parameters.PageIndex,
            parameters.PageSize,
            countOfAllProducts,
            _mapper.Map<IReadOnlyList<ProductDto>>(products));

        return Result<PaginatedResult<ProductDto>>.Ok(result);
    }
    public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
    {
        var specs = new ProductWithTypeAndBrandSpecs(id);
        var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(id, specs, ct);
        if (product == null)
            return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound", $"Product With Id : {id} is Not Found"))
                ;
        // return Result<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
        return _mapper.Map<ProductDto>(product);
    }
    public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
    {
        var brands = await _unitOfWork.GetRepository<ProductBrand,int>().GetAllAsync(ct);
        var data = _mapper.Map<IReadOnlyList<BrandDto>>(brands);
        return Result<IReadOnlyList<BrandDto>>.Ok(data);
    }

    public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
    {
        var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);
        var data = _mapper.Map<IReadOnlyList<TypeDto>>(types);
        return Result<IReadOnlyList<TypeDto>>.Ok(data);
        
    }

    public Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}