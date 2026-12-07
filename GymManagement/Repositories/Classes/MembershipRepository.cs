using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            return await (predicate is null
                ? _dbContext.Memberships.Include(M => M.Member).Include(M => M.Plan).ToListAsync(ct)
                : _dbContext.Memberships.Include(M => M.Member).Include(M => M.Plan).Where(predicate).ToListAsync(ct));
        }
    }
}
