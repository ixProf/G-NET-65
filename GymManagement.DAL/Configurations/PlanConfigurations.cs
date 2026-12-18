using GymManagement_PL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement_PL.Configurations;

public class PlanConfigurations : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.Property(p => p.Name).HasColumnType("varchar").HasMaxLength(50);
        builder.Property(p => p.Description).HasColumnType("varchar").HasMaxLength(500);
        builder.Property(p => p.Price).HasPrecision(10, 2);
        builder.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(p => p.CreatedAt)
            .HasDefaultValueSql("NOW()");

        builder.ToTable(t => t.HasCheckConstraint(
            "PlanDurationCheck",
            "\"DurationDays\" BETWEEN 1 AND 365"
        ));
    }
    
}