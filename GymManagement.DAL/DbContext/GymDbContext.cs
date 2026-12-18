using GymManagement_PL.Configurations;
using GymManagement_PL.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement_PL.Data;

public class GymDbContext : DbContext
{
    public DbSet<Plan> Plans { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=gym_management;Username=prof;Password=Prof_1072005"
        );
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PlanConfigurations());
    }
}