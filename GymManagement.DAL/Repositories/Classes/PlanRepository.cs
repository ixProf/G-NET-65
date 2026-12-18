using GymManagement.DAL.Data;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.DAL.Repositories.Classes;

public class PlanRepository(GymDbContext context) : GenericRepository<Plan>(context), IPlanRepository
{
}
