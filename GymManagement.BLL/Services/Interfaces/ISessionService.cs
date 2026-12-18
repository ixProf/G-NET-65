using GymManagement.BLL.ViewModels;

namespace GymManagement.BLL.Services.Interfaces;

public interface ISessionService
{
    Task<IReadOnlyList<SessionViewModel>> GetAllAsync(CancellationToken ct);
    Task<SessionViewModel?> GetByIdAsync(int id, CancellationToken ct);
    Task<UpdateSessionViewModel?> GetForEditAsync(int id, CancellationToken ct);
    Task<Dictionary<int, string>> GetTrainersAsync(CancellationToken ct);
    Task<Dictionary<int, string>> GetCategoriesAsync(CancellationToken ct);
    Task<string?> CreateAsync(CreateSessionViewModel model, CancellationToken ct);
    Task<string?> UpdateAsync(int id, UpdateSessionViewModel model, CancellationToken ct);
    Task<string?> DeleteAsync(int id, CancellationToken ct);
}
