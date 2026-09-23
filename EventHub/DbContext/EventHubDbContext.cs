using EventHub.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventHub.DbContext;

public class EventHubDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public DbSet<Organizer> Organizers { get; set; }
    public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Attendee> Attendees { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<Registration> Registrations { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=EventHub;Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrganizerProfile>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Biography)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(p => p.Website)
                .IsRequired()
                .HasMaxLength(300);

            entity.Property(p => p.Logo)
                .IsRequired()
                .HasMaxLength(300);

            entity.HasIndex(p => p.OrganizerId)
                .IsUnique();

            entity.HasOne(p => p.Organizer)
                .WithOne(o => o.Profile)
                .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Registration>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Note)
                .HasMaxLength(500)
                .IsRequired(false);

            entity.Property(r => r.RegisteredAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            entity.HasOne(r => r.Attendee)
                .WithMany(a => a.Registrations)
                .HasForeignKey(r => r.AttendeeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.Event)
                .WithMany(e => e.Registrations)
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(r => new
            {
                r.AttendeeId,
                r.EventId
            })
            .IsUnique();
        });

        // Owned Type - Address
        modelBuilder.Entity<Attendee>()
            .OwnsOne(a => a.Address, address =>
            {
                address.Property(a => a.Street)
                    .IsRequired()
                    .HasMaxLength(200);

                address.Property(a => a.City)
                    .IsRequired()
                    .HasMaxLength(100);

                address.Property(a => a.Country)
                    .IsRequired()
                    .HasMaxLength(100);

                address.Property(a => a.PostalCode)
                    .IsRequired()
                    .HasMaxLength(20);
            });

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(EventHubDbContext).Assembly
        );
    }
}