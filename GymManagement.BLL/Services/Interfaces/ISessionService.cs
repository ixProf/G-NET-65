using GymManagement.BLL.ViewModels;

namespace GymManagement.BLL.Services.Interfaces;

public interface ISessionService
{
    Task<IReadOnlyList<SessionViewModel>> GetAllAsync(CancellationToken ct);
    Task<Result<SessionViewModel>> GetByIdAsync(int id, CancellationToken ct);
    Task<Result<UpdateSessionViewModel>> GetForEditAsync(int id, CancellationToken ct);
    Task<Dictionary<int, string>> GetTrainersAsync(CancellationToken ct);
    Task<Dictionary<int, string>> GetCategoriesAsync(CancellationToken ct);
    Task<Result> CreateAsync(CreateSessionViewModel model, CancellationToken ct);
    Task<Result> UpdateAsync(int id, UpdateSessionViewModel model, CancellationToken ct);
    Task<Result> DeleteAsync(int id, CancellationToken ct);
}
