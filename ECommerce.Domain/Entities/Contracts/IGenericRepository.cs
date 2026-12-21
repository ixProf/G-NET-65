using ECommerce.Domain.Entities.Common;

namespace ECommerce.Domain.Entities.Contracts;

public interface IGenericRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
{
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default);
    Task<TEntity?> GetByIdAsync(TKey id, ISpecifications<TEntity, TKey> spec, CancellationToken ct = default);
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default);
    Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default);

    Task<int> CountAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default);
}