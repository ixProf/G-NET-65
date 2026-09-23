namespace EventHub.Entities;

public class OrganizerProfile
{
    public int Id { get; set; }

    public string Biography { get; set; } = null!;
    public string Website { get; set; } = null!;
    public string Logo { get; set; } = null!;

    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
}