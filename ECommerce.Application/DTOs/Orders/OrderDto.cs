using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Application.DTOs.Identity;

namespace ECommerce.Application.DTOs.Orders
{
    public class OrderDto
    {
        [Required]
        public string BasketId { get; set; } = default!;
        [Required]
        public int DeliveryMethodId { get; set; } = default!;
        [Required]
        public AddressDto ShipToAddress { get; set; } = default!;

    }
}