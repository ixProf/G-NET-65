# National Bank - EF Core Code-First

## Create the database (run once)
Package Manager Console:
    Add-Migration InitialCreate
    Update-Database

or CLI:
    dotnet ef migrations add InitialCreate
    dotnet ef database update

Then press F5. `Program.cs` also calls `Database.Migrate()` on startup.

Change the connection string in `Data/BankDbContext.cs` if your SQL Server instance is not `.`
