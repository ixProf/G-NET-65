using EventHub.Configurations;
using EventHub.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventHub;

public class EventHubDbContext : DbContext
{
    public DbSet<Organizer> Organizers => Set<Organizer>();
    public DbSet<OrganizerProfile> OrganizerProfiles => Set<OrganizerProfile>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Attendee> Attendees => Set<Attendee>();
    public DbSet<Badge> Badges => Set<Badge>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1) Fluent API  -> Organizer, OrganizerProfile
        modelBuilder.Entity<Organizer>(b =>
        {
            b.ToTable("Organizers");
            b.HasKey(o => o.Id);
            b.Property(o => o.Name).IsRequired().HasMaxLength(100);
            b.Property(o => o.CompanyName).HasMaxLength(150).IsRequired(false);
            b.Property(o => o.IsVerified).HasDefaultValue(false);

            // 1 : 1  (profile cannot exist without the organizer)
            b.HasOne(o => o.Profile)
             .WithOne(p => p.Organizer)
             .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrganizerProfile>(b =>
        {
            b.ToTable("OrganizerProfiles");
            b.HasKey(p => p.OrganizerId);   // shared primary key
            b.Property(p => p.Bio).HasMaxLength(1000);
            b.Property(p => p.WebsiteUrl).HasMaxLength(300);
            b.Property(p => p.LogoUrl).HasMaxLength(300);
        });

        // 2) Separate configuration classes -> Event, Registration
        modelBuilder.ApplyConfiguration(new EventConfiguration());
        modelBuilder.ApplyConfiguration(new RegistrationConfiguration());

        // 3) Data Annotations -> Attendee, Badge (nothing to write here)
    }

    // Keep the shadow timestamps up to date
    public override int SaveChanges()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<Event>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property("CreatedAt").CurrentValue = now;
                entry.Property("LastModifiedAt").CurrentValue = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property("LastModifiedAt").CurrentValue = now;
            }
        }
        return base.SaveChanges();
    }
}
