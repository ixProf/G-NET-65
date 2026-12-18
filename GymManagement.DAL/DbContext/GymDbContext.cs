using GymManagement.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.DAL.Data;

public class GymDbContext(DbContextOptions<GymDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<GymUser> GymUsers => Set<GymUser>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<HealthRecord> HealthRecords => Set<HealthRecord>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
    }
}
