using ECommerce.Domain.Entities.Common;

namespace ECommerce.Domain.Entities.Contracts;

public interface IUnitOfWork
{
    object ProductRepository { get; }

    IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>;
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}