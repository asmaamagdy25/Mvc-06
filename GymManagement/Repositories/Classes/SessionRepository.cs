using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default)
        {
            var query = _dbContext.Sessions.Include(S => S.Trainer).AsNoTracking();

            return predicate is null
                ? await query.ToListAsync(ct)
                : await query.Where(predicate).ToListAsync(ct);
        }

        public Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return _dbContext.Sessions
                .AsNoTracking()
                .Include(S => S.Trainer)
                .FirstOrDefaultAsync(S => S.Id == id, ct);
        }

        public Task<bool> AnyOverlapAsync(int trainerId, DateTime startDate, DateTime endDate, int? sessionId = null, CancellationToken ct = default)
        {
            return _dbContext.Sessions.AnyAsync(
                S => S.TrainerId == trainerId
                     && S.StartDate < endDate
                     && S.EndDate > startDate
                     && (sessionId == null || S.Id != sessionId), ct);
        }
    }
}
