using ECommerce.Application.AppServices.Contracts;
using ECommerce.Domain.Entities.Contracts;
using ECommerce.Infrastructure.data;
using ECommerce.Infrastructure.DataSeeding;
using ECommerce.Infrastructure.Repositories;
using ECommerce.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace ECommerce.Infrastructure;

public static class InfrastructureServiceRegisteration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<StoreDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                .UseSnakeCaseNamingConvention()
        );
         services.AddDbContext<StoreIdentityDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("IdentityConnection"))
                .UseSnakeCaseNamingConvention());

        services.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
        services.AddKeyedScoped<IDataSeeder, IdentityDataSeeder>("Identity");

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
        services.AddScoped<IBasketRepository, BasketRepository>();

        services.AddSingleton<IConnectionMultiplexer>(config =>
        {
            var redisConnectionString = configuration.GetConnectionString("Redisconnection")
                ?? throw new InvalidOperationException("Redis connection string 'Redisconnection' is not configured.");

            return ConnectionMultiplexer.Connect(redisConnectionString);
        });
        services.AddScoped<ICacheRepository,CacheRepository>();

        var jwtSettingsSection = configuration.GetSection("Jwt").Get<JwtSettings>() ??
            throw new InvalidOperationException("JWT settings are not configured in appsettings.json.");

        services.AddAuthentication(opt =>
        {
            opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.SaveToken = true;
            options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettingsSection.Issuer,
                ValidAudience = jwtSettingsSection.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtSettingsSection.SecretKey)),
                ClockSkew = TimeSpan.FromMinutes(0)
            };
        });

        return services;
    }
}