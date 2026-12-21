using System.Globalization;
using BankSystem.Data;
using BankSystem.Entities;
using BankSystem.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BankSystem;

public static class BankMenu
{
    public static void Run()
    {
        while (true)
        {
            ShowMenu();
            var input = Console.ReadLine()?.Trim();

            if (input == "0")
            {
                Console.WriteLine("Goodbye!");
                return;   // each operation disposes its own DbContext, so the connection is already closed
            }

            Console.WriteLine();
            try
            {
                switch (input)
                {
                    case "1": AddCustomer(); break;
                    case "2": OpenAccount(); break;
                    case "3": UpdateAccountStatus(); break;
                    case "4": RemoveAccountFromCustomer(); break;
                    case "5": ListCustomers(); break;
                    default: ConsoleHelper.Error("Invalid choice. Please enter a number from the menu."); break;
                }
            }
            catch (DbUpdateException ex)
            {
                ConsoleHelper.Error($"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.Error($"Unexpected error: {ex.Message}");
            }

            ConsoleHelper.Pause();
        }
    }

    private static void ShowMenu()
    {
        try { Console.Clear(); } catch (IOException) { }
        Console.WriteLine("==========================================");
        Console.WriteLine("    National Bank - Management");
        Console.WriteLine("==========================================");
        Console.WriteLine("  1) Add a new Customer");
        Console.WriteLine("  2) Open a new Account for a Customer");
        Console.WriteLine("  3) Update Account Status (Active / Closed)");
        Console.WriteLine("  4) Remove an Account from a Customer");
        Console.WriteLine("  5) List all Customers (with accounts)");
        Console.WriteLine("  0) Exit");
        Console.WriteLine("------------------------------------------");
        Console.Write("  Enter choice: ");
    }

    // 1) ------------------------------------------------------------
    private static void AddCustomer()
    {
        using var db = new BankDbContext();
        Console.WriteLine("--- Add New Customer ---");

        var fullName = ConsoleHelper.ReadString("Full Name     ", 100);
        var nationalId = ConsoleHelper.ReadString("National ID    ", 20, id =>
            ConsoleHelper.ValidateNationalId(id)
            ?? (db.Customers.Any(c => c.NationalId == id) ? "A customer with this National ID already exists." : null));
        var dob = ConsoleHelper.ReadDate("Date of Birth ");
        var email = ConsoleHelper.ReadString("Email         ", 150, ConsoleHelper.ValidateEmail);
        var phone = ConsoleHelper.ReadString("Phone         ", 20, ConsoleHelper.ValidatePhone);
        var address = ConsoleHelper.ReadString("Address       ", 200);
        var type = ConsoleHelper.ReadEnum<CustomerType>("Customer Type:");

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dob,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = type
        };

        db.Customers.Add(customer);
        db.SaveChanges();

        Console.WriteLine();
        ConsoleHelper.Success($"Customer created successfully. CustomerId = {customer.Id}");
    }

    // 2) ------------------------------------------------------------
    private static void OpenAccount()
    {
        using var db = new BankDbContext();
        Console.WriteLine("--- Open New Account ---");

        var accountNumber = ConsoleHelper.ReadString("Account Number", 20);
        var accountType = ConsoleHelper.ReadEnum<AccountType>("Account Type:");
        var branchCode = ConsoleHelper.ReadString("Branch Code   ", 10).ToUpperInvariant();
        var customerId = ConsoleHelper.ReadInt("Customer Id   ");
        var role = ConsoleHelper.ReadEnum<OwnershipType>("Ownership Role:");

        ConsoleHelper.Info($"Validating branch '{branchCode}' and customer #{customerId}...");

        var branch = db.Branches.FirstOrDefault(b => b.Code == branchCode);
        if (branch == null) { ConsoleHelper.Error($"Branch '{branchCode}' does not exist."); return; }

        var customer = db.Customers.Find(customerId);
        if (customer == null) { ConsoleHelper.Error($"Customer #{customerId} is not registered."); return; }

        var account = db.Accounts
            .Include(a => a.CustomerAccounts)
            .FirstOrDefault(a => a.AccountNumber == accountNumber);

        if (account == null)
        {
            // Brand new account: the first owner must be the primary holder
            if (role == OwnershipType.CoHolder)
            {
                ConsoleHelper.Error("A new account must have a Primary holder first. Add co-holders afterwards.");
                return;
            }

            account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                BranchCode = branch.Code,
                OpeningDate = DateTime.Today,
                CurrentBalance = 0m
            };
            db.Accounts.Add(account);
        }
        else
        {
            // Joint account: the account already exists, we only add another owner
            if (account.BranchCode != branch.Code || account.AccountType != accountType)
            {
                ConsoleHelper.Error($"Account '{accountNumber}' already exists as a {account.AccountType} account in branch {account.BranchCode}.");
                return;
            }
            if (account.CustomerAccounts.Any(ca => ca.CustomerId == customerId))
            {
                ConsoleHelper.Error($"Customer #{customerId} already owns account '{accountNumber}'.");
                return;
            }
            if (role == OwnershipType.Primary && account.CustomerAccounts.Any(ca => ca.OwnershipType == OwnershipType.Primary))
            {
                ConsoleHelper.Error("This account already has a Primary holder. Choose CoHolder.");
                return;
            }
        }

        db.CustomerAccounts.Add(new CustomerAccount
        {
            Account = account,
            CustomerId = customerId,
            OwnershipStartDate = DateTime.Today,
            OwnershipType = role,
            AccountStatus = AccountStatus.Active
        });

        db.SaveChanges();
        ConsoleHelper.Success($"Account '{accountNumber}' created and linked to customer {customerId} as {role} owner.");
    }

    // 3) ------------------------------------------------------------
    private static void UpdateAccountStatus()
    {
        using var db = new BankDbContext();
        Console.WriteLine("--- Update Account Status ---");

        var accountNumber = ConsoleHelper.ReadString("Account Number", 20);
        var customerId = ConsoleHelper.ReadInt("Customer Id   ");

        var link = db.CustomerAccounts.Find(customerId, accountNumber);
        if (link == null)
        {
            ConsoleHelper.Error($"Customer #{customerId} does not own account '{accountNumber}'.");
            return;
        }

        var status = ConsoleHelper.ReadEnum<AccountStatus>("New Status:");
        link.AccountStatus = status;
        db.SaveChanges();

        ConsoleHelper.Success($"Status updated to {status}.");
    }

    // 4) ------------------------------------------------------------
    private static void RemoveAccountFromCustomer()
    {
        using var db = new BankDbContext();
        Console.WriteLine("--- Remove Account From Customer ---");

        var accountNumber = ConsoleHelper.ReadString("Account Number", 20);
        var customerId = ConsoleHelper.ReadInt("Customer Id   ");

        var link = db.CustomerAccounts.Find(customerId, accountNumber);
        if (link == null)
        {
            ConsoleHelper.Error($"Customer #{customerId} does not own account '{accountNumber}'.");
            return;
        }

        db.CustomerAccounts.Remove(link);
        db.SaveChanges();

        Console.WriteLine();
        ConsoleHelper.Success("  Ownership link deleted.");

        // If nobody owns the account any more, remove the account too
        // (unless it has money or transaction history that must be kept).
        var stillOwned = db.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber);
        if (stillOwned) return;

        var account = db.Accounts.Include(a => a.Transactions).First(a => a.AccountNumber == accountNumber);
        if (account.Transactions.Count == 0 && account.CurrentBalance == 0m)
        {
            db.Accounts.Remove(account);
            db.SaveChanges();
            ConsoleHelper.Info($"      That was the last owner - account '{accountNumber}' was also removed.");
        }
        else
        {
            ConsoleHelper.Info($"      That was the last owner, but account '{accountNumber}' was kept (it has a balance or transaction history).");
        }
    }

    // 5) ------------------------------------------------------------
    private static void ListCustomers()
    {
        using var db = new BankDbContext();
        var customers = db.Customers
            .AsNoTracking()
            .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                    .ThenInclude(a => a.Branch)
            .OrderBy(c => c.Id)
            .ToList();

        Console.WriteLine("--- All Customers ---");
        Console.WriteLine();

        if (customers.Count == 0) { Console.WriteLine("  (no customers)"); return; }

        var inv = CultureInfo.InvariantCulture;
        foreach (var c in customers)
        {
            Console.WriteLine($"  #{c.Id} {c.FullName} ({c.CustomerType})");

            if (c.CustomerAccounts.Count == 0)
            {
                Console.WriteLine("      (no accounts)");
                continue;
            }

            foreach (var ca in c.CustomerAccounts.OrderBy(x => x.AccountNumber))
            {
                var a = ca.Account;
                Console.WriteLine(
                    $"      {a.AccountNumber,-10} {a.AccountType,-9} Balance: {a.CurrentBalance.ToString("N2", inv),12}   " +
                    $"{ca.OwnershipType,-9} {ca.AccountStatus,-7} @ {a.Branch.Name}");
            }
        }
    }
}
