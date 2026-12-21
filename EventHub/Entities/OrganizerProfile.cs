namespace EventHub.Entities;

// Configured with: Fluent API (inside OnModelCreating)
// Dependent side of the 1:1 -> shares the PK with Organizer (cannot exist without it)
public class OrganizerProfile
{
    public int OrganizerId { get; set; }   // PK + FK
    public string? Bio { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? LogoUrl { get; set; }

    public Organizer Organizer { get; set; } = null!;
}
