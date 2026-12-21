namespace BankSystem.Entities;

public class Account
{
    public string AccountNumber { get; set; } = null!;   // PK
    public AccountType AccountType { get; set; }
    public DateTime OpeningDate { get; set; }
    public decimal CurrentBalance { get; set; }

    public string BranchCode { get; set; } = null!;      // FK
    public Branch Branch { get; set; } = null!;

    public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    // Business rule: a transaction automatically adjusts the balance.
    // Deposits increase it. Withdrawals and payments decrease it.
    // Transfers are treated as outgoing (decrease) from the source account.
    public void ApplyTransaction(Transaction transaction)
    {
        switch (transaction.TransactionType)
        {
            case TransactionType.Deposit:
                CurrentBalance += transaction.Amount;
                break;
            case TransactionType.Withdrawal:
            case TransactionType.Payment:
            case TransactionType.Transfer:
                if (CurrentBalance < transaction.Amount)
                    throw new InvalidOperationException("Insufficient balance.");
                CurrentBalance -= transaction.Amount;
                break;
        }
        Transactions.Add(transaction);
    }
}
