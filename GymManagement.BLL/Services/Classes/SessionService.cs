using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels;
using GymManagement.DAL.Data;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;
using MapsterMapper;

namespace GymManagement.BLL.Services.Classes;

public class SessionService(
    ISessionRepository sessions,
    IGenericRepository<Trainer> trainers,
    IGenericRepository<Category> categories,
    IUnitOfWork unitOfWork,
    IMapper mapper) : ISessionService
{
    public async Task<IReadOnlyList<SessionViewModel>> GetAllAsync(CancellationToken ct)
    {
        var rows = await sessions.GetScheduleAsync(ct: ct);
        return rows.Select(ToViewModel).ToList();
    }

    public async Task<Result<SessionViewModel>> GetByIdAsync(int id, CancellationToken ct)
    {
        var rows = await sessions.GetScheduleAsync(id, ct);
        return rows.Count == 0
            ? Result<SessionViewModel>.NotFound("Session not found.")
            : Result<SessionViewModel>.Success(ToViewModel(rows.Single()));
    }

    private SessionViewModel ToViewModel((Session Session, int BookingCount) row)
    {
        var model = mapper.Map<SessionViewModel>(row.Session);
        model.AvailableSlots = row.Session.Capacity - row.BookingCount;
        return model;
    }

    public async Task<Result<UpdateSessionViewModel>> GetForEditAsync(int id, CancellationToken ct)
    {
        var session = await sessions.GetForEditAsync(id, ct);
        return session is null
            ? Result<UpdateSessionViewModel>.NotFound("Session not found.")
            : Result<UpdateSessionViewModel>.Success(mapper.Map<UpdateSessionViewModel>(session));
    }

    public async Task<Dictionary<int, string>> GetTrainersAsync(CancellationToken ct) =>
        (await trainers.GetAllAsync(ct: ct)).OrderBy(t => t.Name).ToDictionary(t => t.Id, t => t.Name);

    public async Task<Dictionary<int, string>> GetCategoriesAsync(CancellationToken ct) =>
        (await categories.GetAllAsync(ct: ct)).OrderBy(c => c.CategoryName).ToDictionary(c => c.Id, c => c.CategoryName);

    public async Task<Result> CreateAsync(CreateSessionViewModel model, CancellationToken ct)
    {
        var validation = await ValidateAsync(model, model.StartDate, model.EndDate, model.TrainerId, ct);
        if (validation.IsFailure)
            return validation;
        if (!await categories.AnyAsync(c => c.Id == model.CategoryId, ct))
            return Result.Failure("Choose an existing category.");

        var session = mapper.Map<Session>(model);
        await sessions.AddAsync(session, ct);
        return await SaveAsync("The selected trainer or category no longer exists.", ct);
    }

    public async Task<Result> UpdateAsync(int id, UpdateSessionViewModel model, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(id, ct);
        if (session is null)
            return Result.NotFound("Session not found.");

        var validation = await ValidateAsync(model, model.StartDate, model.EndDate, model.TrainerId, ct);
        if (validation.IsFailure)
            return validation;

        mapper.Map(model, session);
        sessions.Update(session);
        return await SaveAsync("The selected trainer no longer exists.", ct);
    }

    private async Task<Result> ValidateAsync(object model, DateTime start, DateTime end, int trainerId,
        CancellationToken ct)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(model, new ValidationContext(model), errors, true))
            return Result.Failure(errors[0].ErrorMessage ?? "Invalid session data.");
        if (start == default || end == default || end <= start)
            return Result.Failure("End date must be after start date.");

        var zone = SessionViewModel.GymTimeZone;
        // Treat form values as Cairo wall times, just as the Mapster UTC conversion does.
        if (zone.IsInvalidTime(DateTime.SpecifyKind(start, DateTimeKind.Unspecified)) ||
            zone.IsInvalidTime(DateTime.SpecifyKind(end, DateTimeKind.Unspecified)))
            return Result.Failure("Choose a valid Cairo time outside the daylight saving gap.");
        if (!await trainers.AnyAsync(t => t.Id == trainerId, ct))
            return Result.Failure("Choose an existing trainer.");

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(id, ct);
        if (session is null)
            return Result.NotFound("Session not found.");
        if (session.StartDate > DateTime.UtcNow)
            return Result.Failure("Future sessions cannot be deleted.");
        if (await sessions.AnyAsync(s => s.Id == id && s.Bookings.Any(), ct))
            return Result.Failure("Sessions with bookings cannot be deleted.");

        sessions.Delete(session);
        return await SaveAsync("Sessions with bookings cannot be deleted.", ct);
    }

    private async Task<Result> SaveAsync(string relationshipError, CancellationToken ct)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex) when (ex.GetBaseException() is DbException { SqlState: "23503" })
        {
            // A related record can change between validation and the database write.
            return Result.Failure(relationshipError);
        }
    }
}
