using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Baskets
{
    public class BasketDto
    {
        [Required(ErrorMessage = "Basket Id is required.")]
        public string Id { get; set; } = default!;

        [Required(ErrorMessage = "Basket items are required.")]
        public ICollection<BasketItemDto> Items { get; set; } = [];
    }
}