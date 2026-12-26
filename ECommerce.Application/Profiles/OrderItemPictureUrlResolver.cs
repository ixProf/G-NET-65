using AutoMapper;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Domain.Entities.Orders;
using Microsoft.Extensions.Options;

namespace ECommerce.Application.Profiles;

public class OrderItemPictureUrlResolver : IValueResolver<OrderItem, OrderItemDto, string>
{
    private readonly UrlSettings _urlSettings;

    public OrderItemPictureUrlResolver(IOptions<UrlSettings> options)
    {
        _urlSettings = options.Value;
    }

    public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
    {
        var baseUrl = _urlSettings.BaseUrl.TrimEnd('/');
        var path = source.ItemOrdered.PictureUrl.TrimStart('/');
        return $"{baseUrl}/Files/{path}";
    }

    public class UrlSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
    }
}