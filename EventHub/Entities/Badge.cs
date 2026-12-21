using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Entities;

public enum BadgeTier
{
    Standard = 0,
    VIP = 1
}

// Configured with: Data Annotations only
[Index(nameof(BadgeNumber), IsUnique = true)]
[Index(nameof(AttendeeId), IsUnique = true)]   // enforces "at most one badge per attendee"
public class Badge
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string BadgeNumber { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime IssuedDate { get; set; }

    public BadgeTier Tier { get; set; } = BadgeTier.Standard;

    [ForeignKey(nameof(Attendee))]
    public int AttendeeId { get; set; }

    public Attendee Attendee { get; set; } = null!;
}
