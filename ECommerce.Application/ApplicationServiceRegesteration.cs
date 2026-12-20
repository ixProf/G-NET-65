using ECommerce.Application.Contracts;
using ECommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Application;

public static class ApplicationServiceRegesteration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(c => { }, typeof(ApplicationServiceRegesteration).Assembly);
        return services;
        services.AddScoped<IProductService, ProductService>();
        
    }
}