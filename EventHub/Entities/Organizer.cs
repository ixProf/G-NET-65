using System.ComponentModel.DataAnnotations;

namespace EventHub.Entities;

public class Organizer
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(150)]
    public string? CompanyName { get; set; }

    public bool IsVerified { get; set; }

    public OrganizerProfile Profile { get; set; } = null!;

    public ICollection<Event> Events { get; set; } = new List<Event>();
}