using BankSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankSystem.Configurations;

public class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
{
    public void Configure(EntityTypeBuilder<CustomerAccount> builder)
    {
        builder.ToTable("CustomerAccounts");

        // Composite PK
        builder.HasKey(ca => new { ca.CustomerId, ca.AccountNumber });

        builder.Property(ca => ca.AccountNumber).HasMaxLength(20);
        builder.Property(ca => ca.OwnershipStartDate).HasColumnType("date");
        builder.Property(ca => ca.OwnershipType).HasConversion<string>().HasMaxLength(20);
        builder.Property(ca => ca.AccountStatus).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(ca => ca.Customer)
               .WithMany(c => c.CustomerAccounts)
               .HasForeignKey(ca => ca.CustomerId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ca => ca.Account)
               .WithMany(a => a.CustomerAccounts)
               .HasForeignKey(ca => ca.AccountNumber)
               .OnDelete(DeleteBehavior.Cascade);

        // ---- Seed data ----
        builder.HasData(
            new CustomerAccount { CustomerId = 1, AccountNumber = "2001-CUR", OwnershipStartDate = new DateTime(2022, 2, 1), OwnershipType = OwnershipType.Primary, AccountStatus = AccountStatus.Active },
            new CustomerAccount { CustomerId = 2, AccountNumber = "3000-BUS", OwnershipStartDate = new DateTime(2023, 5, 1), OwnershipType = OwnershipType.Primary, AccountStatus = AccountStatus.Active });
    }
}
