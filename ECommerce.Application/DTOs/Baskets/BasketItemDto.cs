using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Baskets
{
    public class BasketItemDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Product Id must be greater than zero.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Product Name is required.")]
        public string ProductName { get; set; } = default!;

        public string PictureUrl { get; set; } = default!;

        [Range(1, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        [Range(1,50)]
        public int Quantity { get; set; }
    }
}