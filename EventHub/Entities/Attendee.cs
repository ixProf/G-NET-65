using System.ComponentModel.DataAnnotations;

namespace EventHub.Entities;

public class Attendee
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = null!;

    public Address Address { get; set; } = new();

    public Badge? Badge { get; set; }

    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}