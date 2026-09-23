using EventHub.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHub.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> entity)
    {
        entity.HasKey(e => e.Id);

        entity.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(e => e.Description)
            .IsRequired();

        entity.Property(e => e.StartDate)
            .IsRequired();

        entity.Property(e => e.EndDate)
            .IsRequired(false);

        entity.Property(e => e.MaxAttendees)
            .IsRequired();

        entity.ToTable(table =>
            table.HasCheckConstraint(
                "CK_Event_MaxAttendees_Positive",
                "[MaxAttendees] > 0"
            )
        );

        // Organizer 1 : Many Events
        entity.HasOne(e => e.Organizer)
            .WithMany(o => o.Events)
            .HasForeignKey(e => e.OrganizerId)
            .OnDelete(DeleteBehavior.Cascade);

        // Event 1 : Many Sessions
        // Self Referencing Relationship
        entity.HasOne(e => e.ParentEvent)
            .WithMany(e => e.Sessions)
            .HasForeignKey(e => e.ParentEventId)
            .OnDelete(DeleteBehavior.Restrict);

        // Shadow Properties
        entity.Property<DateTime>("CreatedAt")
            .IsRequired()
            .HasDefaultValueSql("GETDATE()");

        entity.Property<DateTime>("UpdatedAt")
            .IsRequired()
            .HasDefaultValueSql("GETDATE()");
    }
}