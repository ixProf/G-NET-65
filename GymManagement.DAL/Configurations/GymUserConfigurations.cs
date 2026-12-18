using GymManagement.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.DAL.Configurations;

public class GymUserConfigurations : IEntityTypeConfiguration<GymUser>
{
    public void Configure(EntityTypeBuilder<GymUser> builder)
    {
        builder.HasDiscriminator<string>("Discriminator")
            .HasValue<Member>(nameof(Member))
            .HasValue<Trainer>(nameof(Trainer));

        builder.Property(u => u.Name).HasMaxLength(50).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(100).IsRequired();
        builder.Property(u => u.Phone).HasMaxLength(11).IsRequired();
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.Phone).IsUnique();

        builder.OwnsOne(u => u.Address, address =>
        {
            address.Property(a => a.Street).HasMaxLength(30).IsRequired();
            address.Property(a => a.City).HasMaxLength(30).IsRequired();
        });
        builder.Navigation(u => u.Address).IsRequired();

        builder.ToTable("GymUsers", table =>
        {
            table.HasCheckConstraint("CK_GymUsers_Phone", "\"Phone\" ~ '^01[0125][0-9]{8}$'");
            table.HasCheckConstraint("CK_GymUsers_Email",
                "\"Email\" ~ '^[^@[:space:]]+@[^@[:space:]]+[.][^@[:space:]]+$'");
            table.HasCheckConstraint("CK_GymUsers_Gender", "\"Gender\" IN (0, 1)");
            table.HasCheckConstraint("CK_GymUsers_Role",
                "(\"Discriminator\" = 'Member' AND \"JoinDate\" IS NOT NULL) OR " +
                "(\"Discriminator\" = 'Trainer' AND \"HireDate\" IS NOT NULL " +
                "AND \"Specialty\" IS NOT NULL AND \"Specialty\" BETWEEN 0 AND 3)");
        });
    }
}
