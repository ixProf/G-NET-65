using MapsterMapper;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels;
using GymManagement.DAL.Data;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes;

public class MemberService(
    IGenericRepository<Member> members,
    IGenericRepository<GymUser> users,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IMemberService
{
    public async Task<IReadOnlyList<MemberToUpdateViewModel>> GetAllAsync(CancellationToken ct = default)
    {
        var records = await members.GetAllAsync(ct: ct);
        return mapper.Map<List<MemberToUpdateViewModel>>(records);
    }

    public CreateMemberViewModel PrepareCreate() => new()
    {
        HealthRecordViewModel = new HealthRecordViewModel()
    };

    public async Task<IReadOnlyList<ValidationResult>> CreateAsync(
        CreateMemberViewModel model, CancellationToken ct = default)
    {
        var errors = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), errors, true);

        var health = model.HealthRecordViewModel;
        if (health is not null)
        {
            var healthErrors = new List<ValidationResult>();
            Validator.TryValidateObject(health, new ValidationContext(health), healthErrors, true);
            foreach (var error in healthErrors)
                errors.Add(new ValidationResult(error.ErrorMessage,
                    error.MemberNames.Select(field => $"{nameof(model.HealthRecordViewModel)}.{field}")));
        }

        if (errors.Count > 0 || health is null)
            return errors;

        // Members and trainers share the same unique email and phone indexes.
        if (await users.AnyAsync(u => u.Email == model.Email, ct))
            errors.Add(new ValidationResult("This email is already registered.", [nameof(model.Email)]));
        if (await users.AnyAsync(u => u.Phone == model.Phone, ct))
            errors.Add(new ValidationResult("This phone number is already registered.", [nameof(model.Phone)]));
        if (errors.Count > 0)
            return errors;

        var now = DateTime.UtcNow;
        var member = mapper.Map<Member>(model);
        member.JoinDate = now;
        member.HealthRecord!.LastUpdate = now;

        await members.AddAsync(member, ct);
        try
        {
            if (await unitOfWork.SaveChangesAsync(ct) == 0)
                errors.Add(new ValidationResult("The member could not be saved."));
        }
        catch (Exception ex) when (ex.GetBaseException() is DbException { SqlState: "23505" })
        {
            // A concurrent registration can win the race after the uniqueness checks.
            errors.Add(new ValidationResult("This email or phone number is already registered."));
        }

        return errors;
    }
}
