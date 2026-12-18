using GymManagement.BLL.ViewModels;

namespace GymManagement.BLL.Services.Interfaces;

public interface ITrainerService
{
    Task<IReadOnlyList<TrainerViewModel>> GetAllAsync(CancellationToken ct);
    Task<TrainerViewModel?> GetByIdAsync(int id, CancellationToken ct);
    Task<string?> CreateAsync(CreateTrainerViewModel model, CancellationToken ct);
    Task<string?> UpdateAsync(int id, UpdateTrainerViewModel model, CancellationToken ct);
    Task<string?> DeleteAsync(int id, CancellationToken ct);
}
