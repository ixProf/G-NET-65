using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Domain.Entities.Products;

namespace ECommerce.Application.Specifications
{
    public class ProductWithSpecification : BaseSpecification<Product,int>
    {
        public ProductWithSpecification(HashSet<int> prodsIds) : base(p => prodsIds.Contains(p.Id))
        {
            
        }
    }
}