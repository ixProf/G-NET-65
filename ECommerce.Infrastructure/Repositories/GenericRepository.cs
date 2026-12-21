using ECommerce.Domain.Entities.Common;
using ECommerce.Domain.Entities.Contracts;
using ECommerce.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class GenericRepository <TEntity, TKey>(StoreDbContext dbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
{
    public void Add(TEntity entity) => dbContext.Set<TEntity>().AddAsync(entity);

    public void Update(TEntity entity) 
        => dbContext.Set<TEntity>().Update(entity);

    public void Delete(TEntity entity) 
        => dbContext.Set<TEntity>().Remove(entity);

    public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        => await dbContext.Set<TEntity>().FindAsync(id, ct);

    public async Task<TEntity?> GetByIdAsync(TKey id, ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
    {
        var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec);
        return await query.FirstOrDefaultAsync(e => e.Id.Equals(id), ct);
    }
    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        => await dbContext.Set<TEntity>().AsNoTracking().ToListAsync();

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
    {

        var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>().AsQueryable(), spec); 
        return await query.AsNoTracking().ToListAsync(ct);
    }

    public Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<int> CountAsync(ISpecifications<TEntity, TKey> spec, CancellationToken ct = default)
    {
        return SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), spec).CountAsync(ct);
    }
}