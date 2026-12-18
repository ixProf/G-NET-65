using GymManagement.DAL.Models;

namespace GymManagement.DAL.Repositories.Interfaces;

public interface ISessionRepository : IGenericRepository<Session>
{
    Task<Session?> GetForEditAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<(Session Session, int BookingCount)>> GetScheduleAsync(
        int? id = null, CancellationToken ct = default);
}
