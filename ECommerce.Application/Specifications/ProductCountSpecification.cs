using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Application.Common;
using ECommerce.Domain.Entities.Products;

namespace ECommerce.Application.Specifications
{
    public class ProductCountSpecification : BaseSpecification<Product, int>
    {
        private ProductQueryParameters parameters;

        public ProductCountSpecification(ProductQueryParameters parameters) 
        : base(p => (!parameters.BrandId.HasValue || p.BrandId == parameters.BrandId.Value)
        && (!parameters.TypeId.HasValue || p.TypeId == parameters.TypeId.Value) 
        && (string.IsNullOrWhiteSpace(parameters.SearchValue) || p.Name.ToLower().Contains(parameters.SearchValue.ToLower())))
        {
            this.parameters = parameters;
        }
    }
}