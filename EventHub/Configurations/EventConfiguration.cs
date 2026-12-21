using EventHub.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHub.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("Events");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).IsRequired().HasMaxLength(4000);
        builder.Property(e => e.StartDate).IsRequired();
        builder.Property(e => e.EndDate).IsRequired(false);
        builder.Property(e => e.MaxAttendees).IsRequired();

        // Shadow properties (exist in DB only, not in the class)
        builder.Property<DateTime>("CreatedAt").HasDefaultValueSql("GETUTCDATE()");
        builder.Property<DateTime>("LastModifiedAt").HasDefaultValueSql("GETUTCDATE()");

        // Organizer 1 : M Events
        builder.HasOne(e => e.Organizer)
               .WithMany(o => o.Events)
               .HasForeignKey(e => e.OrganizerId)
               .OnDelete(DeleteBehavior.Cascade);

        // Self-referencing: Parent 1 : M Sessions
        builder.HasOne(e => e.ParentEvent)
               .WithMany(e => e.Sessions)
               .HasForeignKey(e => e.ParentEventId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
