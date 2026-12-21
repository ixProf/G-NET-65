using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Entities;

// Configured with: Data Annotations only
[Index(nameof(Email), IsUnique = true)]
public class Attendee
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required, MaxLength(150), EmailAddress]
    public string Email { get; set; } = null!;

    // Owned type (value object) -> columns inside the Attendees table
    public Address HomeAddress { get; set; } = null!;

    public Badge? Badge { get; set; }                       // 1 : 0..1
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
}

[Owned]
public class Address
{
    [Required, MaxLength(150)]
    public string Street { get; set; } = null!;

    [Required, MaxLength(80)]
    public string City { get; set; } = null!;

    [Required, MaxLength(80)]
    public string Country { get; set; } = null!;

    [Required, MaxLength(20)]
    public string PostalCode { get; set; } = null!;
}
