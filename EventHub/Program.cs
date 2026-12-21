using EventHub;
using EventHub.Entities;
using Microsoft.EntityFrameworkCore;

using var db = new EventHubDbContext();
db.Database.EnsureDeleted();
db.Database.EnsureCreated();

// Organizer + profile (1:1)
var organizer = new Organizer
{
    Name = "Ahmed Ali",
    CompanyName = "TechCorp",
    IsVerified = true,
    Profile = new OrganizerProfile
    {
        Bio = "We organize tech events.",
        WebsiteUrl = "https://techcorp.example",
        LogoUrl = "https://techcorp.example/logo.png"
    }
};

// Parent event + sessions (self-reference)
var conference = new Event
{
    Title = "Tech Conference 2027",
    Description = "Annual technology conference.",
    StartDate = new DateTime(2027, 3, 10, 9, 0, 0),
    EndDate = new DateTime(2027, 3, 10, 18, 0, 0),
    MaxAttendees = 500,
    Organizer = organizer,
    Sessions =
    {
        new Event { Title = "EF Core Workshop", Description = "Hands-on EF Core.",
                    StartDate = new DateTime(2027, 3, 10, 10, 0, 0), MaxAttendees = 50, Organizer = organizer },
        new Event { Title = "Cloud Workshop", Description = "Intro to cloud.",
                    StartDate = new DateTime(2027, 3, 10, 14, 0, 0), MaxAttendees = 40, Organizer = organizer }
    }
};

// Attendee + owned address + badge + registration (M:M with payload)
var attendee = new Attendee
{
    FullName = "Sara Mohamed",
    Email = "sara@example.com",
    HomeAddress = new Address { Street = "12 Nile St", City = "Assiut", Country = "Egypt", PostalCode = "71511" },
    Badge = new Badge { BadgeNumber = "BDG-0001", IssuedDate = DateTime.Today, Tier = BadgeTier.Standard }
};
attendee.Registrations.Add(new Registration { Event = conference, Note = "Looking forward to it!" });

db.AddRange(organizer, conference, attendee);
db.SaveChanges();

// Read back
var events = db.Events
    .Include(e => e.Sessions)
    .Include(e => e.Registrations)
    .Where(e => e.ParentEventId == null)
    .ToList();

foreach (var e in events)
{
    var created = db.Entry(e).Property<DateTime>("CreatedAt").CurrentValue; // shadow property
    Console.WriteLine($"{e.Title} | Sessions: {e.Sessions.Count} | Registrations: {e.Registrations.Count} | CreatedAt: {created:u}");
}
