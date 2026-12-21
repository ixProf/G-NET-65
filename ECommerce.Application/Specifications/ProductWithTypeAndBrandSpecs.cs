using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Application.Common;
using ECommerce.Domain.Entities.Products;

namespace ECommerce.Application.Specifications
{
    public class ProductWithTypeAndBrandSpecs : BaseSpecification<Product, int>
    {
        private ProductQueryParameters? parameters;

        public ProductWithTypeAndBrandSpecs(int? brandId, ProductQueryParameters parameters) : base(p => (!parameters.BrandId.HasValue || p.BrandId == parameters.BrandId.Value) &&
        (!parameters.TypeId.HasValue || p.TypeId == parameters.TypeId.Value) && (string.IsNullOrWhiteSpace(parameters.SearchValue) || p.Name.ToLower().Contains(parameters.SearchValue.ToLower())))
        {
            AddInclude(p => p.Brand);
            AddInclude(p => p.Type);
            
            switch (parameters.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    break;
            }
            ApplyPagination(parameters.PageSize, parameters.PageIndex);
        }
        public ProductWithTypeAndBrandSpecs(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.Brand);
            AddInclude(p => p.Type);
        }

        public ProductWithTypeAndBrandSpecs(ProductQueryParameters parameters)
        {
            this.parameters = parameters;
        }
    }
}