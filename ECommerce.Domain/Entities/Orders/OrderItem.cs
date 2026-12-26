using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Domain.Entities.Common;

namespace ECommerce.Domain.Entities.Orders
{
    public class OrderItem : BaseEntity<int>
    {
        public ProductItemOrder ItemOrdered { get; set; } = default!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public object Product { get; set; }
    }
}