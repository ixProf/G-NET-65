using ECommerce.Domain.Entities.Contracts;
using ECommerce.Infrastructure.DataSeeding;
using ECommerce.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace ECommerce.Infrastructure;

public static class InfrastructureServiceRegisteration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<StoreDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IDataSeeder, CatalogDataSeeder>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
        services.AddScoped<IBasketRepository, BasketRepository>();

        services.AddSingleton<IConnectionMultiplexer>(config =>
        {
            var redisConnectionString = configuration.GetConnectionString("Redisconnection")
                ?? throw new InvalidOperationException("Redis connection string 'Redisconnection' is not configured.");

            return ConnectionMultiplexer.Connect(redisConnectionString);
        });
        return services;
    }
}