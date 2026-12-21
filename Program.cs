using BankSystem;
using BankSystem.Data;
using Microsoft.EntityFrameworkCore;

// Apply pending migrations (creates the database and inserts the seed data)
using (var db = new BankDbContext())
{
    db.Database.Migrate();
}

BankMenu.Run();
