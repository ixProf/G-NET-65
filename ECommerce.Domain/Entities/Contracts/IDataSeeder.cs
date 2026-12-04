namespace ECommerce.Domain.Entities.Contracts;

public interface IDataSeeder
{
    Task SeedDataAsync(CancellationToken ct =  default);
}