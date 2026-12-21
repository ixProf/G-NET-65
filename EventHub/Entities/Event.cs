namespace EventHub.Entities;

// Configured with: separate configuration class (EventConfiguration)
// CreatedAt / LastModifiedAt are SHADOW properties -> not declared here on purpose
public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int MaxAttendees { get; set; }

    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;

    // Self-referencing: Session -> Parent event
    public int? ParentEventId { get; set; }
    public Event? ParentEvent { get; set; }
    public ICollection<Event> Sessions { get; set; } = new List<Event>();

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}
