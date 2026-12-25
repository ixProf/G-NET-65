using ECommerce.Domain.Entities.Contracts;
namespace ECommerce.API.Extensions;

public static class WebApplicationExtension
{
    public static async Task<WebApplication> SeedAndMigrationDataAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
        var identitySeeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Identity");
        await seeder.SeedDataAsync();
        await identitySeeder.SeedDataAsync();

        return app;
    }

}