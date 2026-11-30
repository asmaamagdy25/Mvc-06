using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext dbContext = new GymDbContext();

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
            => await dbContext.Plans.ToListAsync(ct);
    }
}
