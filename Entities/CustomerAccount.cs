namespace BankSystem.Entities;

// Join entity for the M:M "Have" relationship (Customer <-> Account) with its own attributes
public class CustomerAccount
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public string AccountNumber { get; set; } = null!;
    public Account Account { get; set; } = null!;

    public DateTime OwnershipStartDate { get; set; }
    public OwnershipType OwnershipType { get; set; }
    public AccountStatus AccountStatus { get; set; }
}
