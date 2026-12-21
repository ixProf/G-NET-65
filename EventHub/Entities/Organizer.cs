namespace EventHub.Entities;

// Configured with: Fluent API (inside OnModelCreating)
public class Organizer
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? CompanyName { get; set; }
    public bool IsVerified { get; set; }

    public OrganizerProfile? Profile { get; set; }          // 1 : 1
    public ICollection<Event> Events { get; set; } = new List<Event>(); // 1 : M
}
