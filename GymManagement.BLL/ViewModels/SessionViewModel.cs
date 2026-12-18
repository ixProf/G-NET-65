namespace GymManagement.BLL.ViewModels;

public class SessionViewModel
{
    public int Id { get; set; }
    public string Description { get; set; } = default!;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string TrainerName { get; set; } = default!;
    public string CategoryName { get; set; } = default!;
    public int AvailableSlots { get; set; }

    // Computed properties
    public string DateDisplay => $"{StartDate:MMM dd, yyyy}";
    public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
    public TimeSpan Duration => EndDate - StartDate;
    public static TimeZoneInfo GymTimeZone { get; } = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");

    public string Status
    {
        get
        {
            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, GymTimeZone);
            return StartDate > now ? "Upcoming" : EndDate >= now ? "Ongoing" : "Completed";
        }
    }
}
