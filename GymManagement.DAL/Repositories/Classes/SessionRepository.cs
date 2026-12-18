using GymManagement.DAL.Data;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.DAL.Repositories.Classes;

public class SessionRepository(GymDbContext context) : GenericRepository<Session>(context), ISessionRepository
{
    public Task<Session?> GetForEditAsync(int id, CancellationToken ct = default) =>
        _set.AsNoTracking().SingleOrDefaultAsync(s => s.Id == id, ct);

    public async Task<IReadOnlyList<(Session Session, int BookingCount)>> GetScheduleAsync(
        int? id = null, CancellationToken ct = default)
    {
        var query = _set.AsNoTracking();
        if (id.HasValue)
            query = query.Where(s => s.Id == id.Value);

        var rows = await query.Include(s => s.Trainer)
            .Include(s => s.Category)
            .OrderBy(s => s.StartDate)
            .Select(s => new { Session = s, BookingCount = s.Bookings.Count })
            .ToListAsync(ct);

        return rows.Select(row => (row.Session, row.BookingCount)).ToList();
    }
}
