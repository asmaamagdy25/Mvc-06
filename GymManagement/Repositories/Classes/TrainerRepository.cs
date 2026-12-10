using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;

namespace GymManagement.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
        }
    }
}
