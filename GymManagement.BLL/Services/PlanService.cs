using MapsterMapper;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.DAL.Data;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepository;
    private readonly IUnitOfWork _unitOfWork;

    private readonly IMapper _mapper;

    public PlanService(IPlanRepository planRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _planRepository = planRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PlanDto>> GetAllAsync(CancellationToken ct = default)
    {
        return _mapper.Map<List<PlanDto>>(await _planRepository.GetAllAsync(ct: ct));
    }

    public Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _planRepository.GetByIdAsync(id, ct);
    }

    public async Task<bool> AddAsync(Plan plan, CancellationToken ct = default)
    {
        if (!IsValid(plan))
            return false;

        plan.Id = 0;
        plan.CreatedAt = plan.UpdatedAt = DateTime.UtcNow;
        await _planRepository.AddAsync(plan, ct);
        return await _unitOfWork.SaveChangesAsync(ct) > 0;
    }

    public async Task<bool> UpdateAsync(Plan plan, CancellationToken ct = default)
    {
        if (!IsValid(plan))
            return false;

        var existing = await _planRepository.GetByIdAsync(plan.Id, ct);
        if (existing is null)
            return false;

        var changed = existing.Name != plan.Name || existing.Description != plan.Description
            || existing.DurationDays != plan.DurationDays || existing.Price != plan.Price;

        if (changed && await HasActiveMembershipAsync(plan.Id, ct))
            return false;

        _mapper.Map(plan, existing);
        if (changed)
            existing.UpdatedAt = DateTime.UtcNow;

        _planRepository.Update(existing);
        var saved = await _unitOfWork.SaveChangesAsync(ct);
        return saved > 0 || !changed;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, ct);
        if (plan is null)
            return false;

        if (await _planRepository.AnyAsync(p => p.Id == id && p.Memberships.Any(), ct))
            return false;

        _planRepository.Delete(plan);
        return await _unitOfWork.SaveChangesAsync(ct) > 0;
    }

    public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, ct);
        if (plan is null)
            return false;

        if (plan.IsActive && await HasActiveMembershipAsync(id, ct))
            return false;

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.UtcNow;
        _planRepository.Update(plan);
        return await _unitOfWork.SaveChangesAsync(ct) > 0;
    }

    private Task<bool> HasActiveMembershipAsync(int id, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        return _planRepository.AnyAsync(p => p.Id == id && p.Memberships.Any(m => m.EndDate > now), ct);
    }

    private static bool IsValid(Plan plan)
    {
        return !string.IsNullOrWhiteSpace(plan.Name) && plan.Name.Length <= 50
            && !string.IsNullOrWhiteSpace(plan.Description) && plan.Description.Length <= 200
            && plan.DurationDays is >= 1 and <= 365
            && plan.Price is >= -99_999_999.99m and <= 99_999_999.99m
            && decimal.Round(plan.Price, 2) == plan.Price;
    }
}
