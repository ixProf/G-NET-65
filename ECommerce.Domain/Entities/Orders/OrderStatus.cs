using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerce.Domain.Entities.Orders
{
    public enum OrderStatus
    {
        Pending,
        PaymentReceived,
        PaymentFaild,
        Delivered,
        Cancelled
    }
}