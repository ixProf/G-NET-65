using System.ComponentModel.DataAnnotations;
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

    public async Task<SessionViewModel?> GetByIdAsync(int id, CancellationToken ct)
    {
        var rows = await sessions.GetScheduleAsync(id, ct);
        return rows.Select(ToViewModel).SingleOrDefault();
    }

    private SessionViewModel ToViewModel((Session Session, int BookingCount) row)
    {
        var model = mapper.Map<SessionViewModel>(row.Session);
        model.AvailableSlots = row.Session.Capacity - row.BookingCount;
        return model;
    }

    public async Task<UpdateSessionViewModel?> GetForEditAsync(int id, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(id, ct);
        return session is null ? null : mapper.Map<UpdateSessionViewModel>(session);
    }

    public async Task<Dictionary<int, string>> GetTrainersAsync(CancellationToken ct) =>
        (await trainers.GetAllAsync(ct: ct)).OrderBy(t => t.Name).ToDictionary(t => t.Id, t => t.Name);

    public async Task<Dictionary<int, string>> GetCategoriesAsync(CancellationToken ct) =>
        (await categories.GetAllAsync(ct: ct)).OrderBy(c => c.CategoryName).ToDictionary(c => c.Id, c => c.CategoryName);

    public async Task<string?> CreateAsync(CreateSessionViewModel model, CancellationToken ct)
    {
        var error = await ValidateAsync(model, model.StartDate, model.EndDate, model.TrainerId, ct);
        if (error is not null)
            return error;
        if (!await categories.AnyAsync(c => c.Id == model.CategoryId, ct))
            return "Choose an existing category.";

        var session = mapper.Map<Session>(model);
        await sessions.AddAsync(session, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return null;
    }

    public async Task<string?> UpdateAsync(int id, UpdateSessionViewModel model, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(id, ct);
        if (session is null)
            return "Session not found.";

        var error = await ValidateAsync(model, model.StartDate, model.EndDate, model.TrainerId, ct);
        if (error is not null)
            return error;

        mapper.Map(model, session);
        sessions.Update(session);
        await unitOfWork.SaveChangesAsync(ct);
        return null;
    }

    private async Task<string?> ValidateAsync(object model, DateTime start, DateTime end, int trainerId,
        CancellationToken ct)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(model, new ValidationContext(model), errors, true))
            return errors[0].ErrorMessage;
        if (start == default || end == default || end <= start)
            return "End date must be after start date.";

        var zone = SessionViewModel.GymTimeZone;
        if (zone.IsInvalidTime(start) || zone.IsInvalidTime(end))
            return "Choose a valid Cairo time outside the daylight saving gap.";
        if (!await trainers.AnyAsync(t => t.Id == trainerId, ct))
            return "Choose an existing trainer.";

        return null;
    }

    public async Task<string?> DeleteAsync(int id, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(id, ct);
        if (session is null)
            return "Session not found.";
        if (session.StartDate > DateTime.UtcNow)
            return "Future sessions cannot be deleted.";
        if (await sessions.AnyAsync(s => s.Id == id && s.Bookings.Any(), ct))
            return "Sessions with bookings cannot be deleted.";

        sessions.Delete(session);
        await unitOfWork.SaveChangesAsync(ct);
        return null;
    }
}
