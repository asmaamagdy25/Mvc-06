using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;

namespace GymManagement.Repositories.Classes
{

    public class TestPlanRepository : IPlanRepository
    {
        private static readonly List<Plan> _plans = new()
        {
            new Plan { Id = 1, Name = "Test Plan", Description = "Fake data", DurationDays = 30, Price = 100, IsActive = true }
        };

        public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default) => Task.FromResult<IEnumerable<Plan>>(_plans);
        public Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default) => Task.FromResult(_plans.FirstOrDefault(p => p.Id == id));
        public Task<int> UpdateAsync(CancellationToken ct = default) => Task.FromResult(1);
    }
}
