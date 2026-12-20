using ECommerce.Domain.Entities.Common;
using ECommerce.Domain.Entities.Contracts;
using Microsoft.EntityFrameworkCore;
using ECommerce.Domain.Entities.Contracts;
namespace ECommerce.Infrastructure.Repositories;

public class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
{
    private readonly Dictionary<string, object> _repositories = [];
    public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
    {
        var typeName = typeof(TEntity).Name;
        if (_repositories.TryGetValue(typeName, out object? value))
            return (IGenericRepository<TEntity, TKey>)value;
        else 
        {
            var repo = new GenericRepository<TEntity, TKey>(dbContext);
            _repositories[typeName] = repo;
            return repo;
        }
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}