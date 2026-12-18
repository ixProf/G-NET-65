namespace GymManagement.BLL.Services;

public sealed record PlanDto(int Id, string Name, string Description, int DurationDays, decimal Price, bool IsActive);
