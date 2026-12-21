using BankSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankSystem.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.FullName).IsRequired().HasMaxLength(100);
        builder.Property(c => c.NationalId).IsRequired().HasMaxLength(20);
        builder.Property(c => c.DateOfBirth).HasColumnType("date");
        builder.Property(c => c.Email).IsRequired().HasMaxLength(150);
        builder.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Address).IsRequired().HasMaxLength(200);
        builder.Property(c => c.CustomerType).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(c => c.NationalId).IsUnique();

        // ---- Seed data ----
        builder.HasData(
            new Customer { Id = 1, FullName = "Ahmed Ali", NationalId = "29001011234567", DateOfBirth = new DateTime(1990, 1, 1),
                           Email = "ahmed.ali@gmail.com", PhoneNumber = "01099990001", Address = "15 Nasr City, Cairo", CustomerType = CustomerType.Individual },
            new Customer { Id = 2, FullName = "Nile Trading LLC", NationalId = "30501011234568", DateOfBirth = new DateTime(2005, 1, 1),
                           Email = "info@niletrading.com", PhoneNumber = "01099990002", Address = "3 Smouha, Alexandria", CustomerType = CustomerType.Business });
    }
}
