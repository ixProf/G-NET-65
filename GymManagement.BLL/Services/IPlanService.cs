using GymManagement.DAL.Models;

namespace GymManagement.BLL.Services.Interfaces;

public interface IPlanService
{
    Task<IEnumerable<PlanDto>> GetAllAsync(CancellationToken ct = default);
    Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> AddAsync(Plan plan, CancellationToken ct = default);
    Task<bool> UpdateAsync(Plan plan, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default);
}
