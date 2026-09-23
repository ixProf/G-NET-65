using EventHub.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHub.Configurations;

public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
{
    public void Configure(EntityTypeBuilder<Badge> entity)
    {
        entity.HasKey(b => b.Id);

        entity.Property(b => b.BadgeNumber)
            .IsRequired()
            .HasMaxLength(50);

        entity.HasIndex(b => b.BadgeNumber)
            .IsUnique();

        entity.Property(b => b.IssuedDate)
            .IsRequired();

        entity.Property(b => b.Tier)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        entity.HasIndex(b => b.AttendeeId)
            .IsUnique();

        entity.HasOne(b => b.Attendee)
            .WithOne(a => a.Badge)
            .HasForeignKey<Badge>(b => b.AttendeeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}