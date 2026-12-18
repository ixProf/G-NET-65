using System.Linq.Expressions;
using GymManagement.DAL.Data;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace GymManagement.DAL.Repositories.Classes;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly GymDbContext _context;
    protected readonly DbSet<T> _set;

    public GenericRepository(GymDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
    {
        var query = tracking ? _set.AsTracking() : _set.AsNoTracking();
        return await query.ToListAsync(ct);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _set.FindAsync([id], ct);
    }

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
    {
        return _set.AnyAsync(predicate, ct);
    }

    public async Task AddAsync(T entity, CancellationToken ct = default)
    {
        await _set.AddAsync(entity, ct);
    }

    public void Update(T entity)
    {
        var tracked = FindTracked(entity);
        if (tracked is null)
            _set.Update(entity);
        else if (!ReferenceEquals(tracked.Entity, entity))
            tracked.CurrentValues.SetValues(entity);
    }

    public void Delete(T entity)
    {
        _set.Remove(FindTracked(entity)?.Entity ?? entity);
    }

    private EntityEntry<T>? FindTracked(T entity)
    {
        var entry = _context.Entry(entity);
        if (entry.State != EntityState.Detached)
            return entry;

        var key = entry.Metadata.FindPrimaryKey()!.Properties.Single();
        return _set.Local.FindEntry(entry.Property<int>(key.Name).CurrentValue);
    }
}
