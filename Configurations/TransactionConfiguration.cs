using BankSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankSystem.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions", t => t.HasCheckConstraint("CK_Transactions_Amount", "[Amount] > 0"));
        builder.HasKey(t => t.TransactionNumber);

        builder.Property(t => t.TransactionDate).HasDefaultValueSql("GETDATE()");
        builder.Property(t => t.Amount).HasPrecision(18, 2);
        builder.Property(t => t.TransactionType).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.Note).HasMaxLength(250).IsRequired(false);
        builder.Property(t => t.AccountNumber).IsRequired().HasMaxLength(20);

        // Account 1 : M Transactions  (Related)
        builder.HasOne(t => t.Account)
               .WithMany(a => a.Transactions)
               .HasForeignKey(t => t.AccountNumber)
               .OnDelete(DeleteBehavior.Cascade);

        // ---- Seed data (consistent with the seeded balances) ----
        builder.HasData(
            new Transaction { TransactionNumber = 1, AccountNumber = "2001-CUR", TransactionDate = new DateTime(2022, 2, 1),  Amount = 20000m,  TransactionType = TransactionType.Deposit,    Note = "Initial deposit" },
            new Transaction { TransactionNumber = 2, AccountNumber = "2001-CUR", TransactionDate = new DateTime(2022, 3, 5),  Amount = 4600m,   TransactionType = TransactionType.Withdrawal, Note = "ATM withdrawal" },
            new Transaction { TransactionNumber = 3, AccountNumber = "3000-BUS", TransactionDate = new DateTime(2023, 5, 1),  Amount = 150000m, TransactionType = TransactionType.Deposit,    Note = "Company capital" },
            new Transaction { TransactionNumber = 4, AccountNumber = "3000-BUS", TransactionDate = new DateTime(2023, 6, 10), Amount = 30000m,  TransactionType = TransactionType.Payment,    Note = "Supplier payment" });
    }
}
