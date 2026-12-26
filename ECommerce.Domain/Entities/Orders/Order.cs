using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Domain.Entities.Common;

namespace ECommerce.Domain.Entities.Orders
{
    public class Order : BaseEntity<Guid>
    {
        
        public Order(string buyerEmail,OrderAddress shipToAddress, 
            ICollection<OrderItem> items, DeliveryMethod deliveryMethod, decimal subTotal)
        {
            BuyerEmail = buyerEmail;
            ShipToAddress = shipToAddress;
            Items = items;
            SubTotal = subTotal;
        }
        public string BuyerEmail { get; set; } = default!;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public OrderAddress ShipToAddress { get; set; } = default!;

        public ICollection<OrderItem> Items {get; set;} = [];
        public DeliveryMethod DeliveryMethod { get; set; } = default!;

        public int DeliveryMethodId {get; set;}
        public decimal SubTotal {get; set;}

        public decimal GetTotal() => SubTotal + (DeliveryMethod?.Cost ?? 0); 

    }
}