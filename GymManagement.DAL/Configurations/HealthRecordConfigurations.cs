using GymManagement.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.DAL.Configurations;

public class HealthRecordConfigurations : IEntityTypeConfiguration<HealthRecord>
{
    public void Configure(EntityTypeBuilder<HealthRecord> builder)
    {
        builder.Property(h => h.BloodType).HasMaxLength(5).IsRequired();
        builder.Property(h => h.Note).HasMaxLength(500);
        builder.Property(h => h.LastUpdate).HasDefaultValueSql("NOW()");

        builder.HasOne(h => h.Member)
            .WithOne(m => m.HealthRecord)
            .HasForeignKey<HealthRecord>(h => h.MemberId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
