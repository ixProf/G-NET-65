using ECommerce.Domain.Entities.Common;

namespace ECommerce.Domain.Entities.Products;

public class ProductBrand: BaseEntity<int>
{
    public string Name { get; set; } = default;
}