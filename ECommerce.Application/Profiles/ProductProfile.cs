using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Application.DTOs.Products;
using ECommerce.Domain.Entities.Products;

namespace ECommerce.Application.Profiles;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<ProductBrand, BrandDto>();
        CreateMap<ProductType, ProductDto>();
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.ProductBrand, opt => opt.MapFrom(src => src.Brand.Name))
            .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => src.Type.Name))
            .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<PictureUrlResolver>());

    }
}