using BankSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankSystem.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts", t => t.HasCheckConstraint("CK_Accounts_CurrentBalance", "[CurrentBalance] >= 0"));
        builder.HasKey(a => a.AccountNumber);

        builder.Property(a => a.AccountNumber).HasMaxLength(20);
        builder.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20);
        builder.Property(a => a.OpeningDate).HasColumnType("date");
        builder.Property(a => a.CurrentBalance).HasPrecision(18, 2);
        builder.Property(a => a.BranchCode).IsRequired().HasMaxLength(10);

        // Branch 1 : M Accounts  (Belong)
        builder.HasOne(a => a.Branch)
               .WithMany(b => b.Accounts)
               .HasForeignKey(a => a.BranchCode)
               .OnDelete(DeleteBehavior.Restrict);

        // ---- Seed data ----
        builder.HasData(
            new Account { AccountNumber = "2001-CUR", AccountType = AccountType.Current,  OpeningDate = new DateTime(2022, 2, 1), CurrentBalance = 15400m,  BranchCode = "CAI-01" },
            new Account { AccountNumber = "3000-BUS", AccountType = AccountType.Business, OpeningDate = new DateTime(2023, 5, 1), CurrentBalance = 120000m, BranchCode = "ALX-01" });
    }
}
