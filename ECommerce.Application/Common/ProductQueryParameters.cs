using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerce.Application.Common
{
    public class ProductQueryParameters
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public string? SearchValue { get; set; }

        public ProductSortingOptions Sort { get; set; }

        public int PageIndex {get; set;} = 1;

        private const int defaultPageSize = 5;

        private const int maxPageSize = 10;
        private int _pageSize = defaultPageSize;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > maxPageSize ? maxPageSize : (value < defaultPageSize ? defaultPageSize : value);
        }

    }
}