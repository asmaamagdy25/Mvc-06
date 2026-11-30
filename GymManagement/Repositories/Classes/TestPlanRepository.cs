using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;

namespace GymManagement.Repositories.Classes
{

    public class TestPlanRepository : IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            IEnumerable<Plan> plans = new List<Plan>
            {
                new Plan { Id = 1, Name = "Test Plan", Description = "Fake data", DurationDays = 30, Price = 100, IsActive = true }
            };
            return Task.FromResult(plans);
        }
    }
}
