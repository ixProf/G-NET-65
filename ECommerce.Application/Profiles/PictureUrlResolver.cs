using AutoMapper;
using ECommerce.Application.DTOs.Products;
using ECommerce.Domain.Entities.Products;
using Microsoft.Extensions.Options;

namespace ECommerce.Application.Profiles;

public class PictureUrlResolver : IValueResolver<Product, ProductDto, string>
{
    private readonly UrlSettings _urlSettings;
    public PictureUrlResolver(IOptions<UrlSettings> options)
    {
        _urlSettings = options.Value;
    }

    public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
    {
        var baseUrl = _urlSettings.BaseUrl.TrimEnd('/');
        var path = source.PictureUrl.TrimStart('/');
        return $"{baseUrl}/Files/{path}";
    }

    public class UrlSettings
    {
        public string BaseUrl { get; set; }
    }
}