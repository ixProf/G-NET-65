using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels;
using GymManagement.DAL.Data;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;
using MapsterMapper;

namespace GymManagement.BLL.Services.Classes;

public class TrainerService(
    IGenericRepository<Trainer> trainers,
    IGenericRepository<GymUser> users,
    IUnitOfWork unitOfWork,
    IMapper mapper) : ITrainerService
{
    public async Task<IReadOnlyList<TrainerViewModel>> GetAllAsync(CancellationToken ct)
    {
        return mapper.Map<List<TrainerViewModel>>(await trainers.GetAllAsync(ct: ct));
    }

    public async Task<TrainerViewModel?> GetByIdAsync(int id, CancellationToken ct)
    {
        var trainer = await trainers.GetByIdAsync(id, ct);
        return trainer is null ? null : mapper.Map<TrainerViewModel>(trainer);
    }

    public async Task<string?> CreateAsync(CreateTrainerViewModel model, CancellationToken ct)
    {
        var error = await ValidateAsync(model, null, ct);
        if (error is not null)
            return error;

        var trainer = mapper.Map<Trainer>(model);
        trainer.HireDate = DateTime.UtcNow;
        await trainers.AddAsync(trainer, ct);
        return await SaveProfileAsync(ct);
    }

    public async Task<string?> UpdateAsync(int id, UpdateTrainerViewModel model, CancellationToken ct)
    {
        var trainer = await trainers.GetByIdAsync(id, ct);
        if (trainer is null)
            return "Trainer not found.";

        var error = await ValidateAsync(model, id, ct);
        if (error is not null)
            return error;

        mapper.Map<UpdateTrainerViewModel, Trainer>(model, trainer);
        mapper.Map<UpdateTrainerViewModel, Address>(model, trainer.Address);
        trainers.Update(trainer);
        return await SaveProfileAsync(ct);
    }

    private async Task<string?> ValidateAsync(UpdateTrainerViewModel model, int? id, CancellationToken ct)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(model, new ValidationContext(model), errors, true))
            return errors[0].ErrorMessage;

        if (await users.AnyAsync(u => u.Id != id && u.Email == model.Email, ct))
            return "This email is already registered.";
        if (await users.AnyAsync(u => u.Id != id && u.Phone == model.Phone, ct))
            return "This phone number is already registered.";
        return null;
    }

    private async Task<string?> SaveProfileAsync(CancellationToken ct)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            return null;
        }
        catch (Exception ex) when (ex.GetBaseException() is DbException { SqlState: "23505" })
        {
            return "This email or phone number is already registered.";
        }
    }

    public async Task<string?> DeleteAsync(int id, CancellationToken ct)
    {
        var trainer = await trainers.GetByIdAsync(id, ct);
        if (trainer is null)
            return "Trainer not found.";
        if (await trainers.AnyAsync(t => t.Id == id && t.Sessions.Any(), ct))
            return "This trainer is still assigned to sessions.";

        trainers.Delete(trainer);
        await unitOfWork.SaveChangesAsync(ct);
        return null;
    }
}
