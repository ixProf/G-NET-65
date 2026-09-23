namespace EFAssignment01;
using Microsoft.EntityFrameworkCore;

public class AppDb : DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Category> Categories { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=ReadMoreBooks;Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }
}