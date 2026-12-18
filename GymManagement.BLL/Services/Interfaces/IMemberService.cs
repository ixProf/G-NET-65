using System.ComponentModel.DataAnnotations;
using GymManagement.BLL.ViewModels;

namespace GymManagement.BLL.Services.Interfaces;

public interface IMemberService
{
    Task<IReadOnlyList<MemberToUpdateViewModel>> GetAllAsync(CancellationToken ct = default);
    CreateMemberViewModel PrepareCreate();
    Task<IReadOnlyList<ValidationResult>> CreateAsync(CreateMemberViewModel model, CancellationToken ct = default);
}
