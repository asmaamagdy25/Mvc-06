using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public new async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members
                .AsNoTracking()
                .Include(M => M.Memberships)
                .ThenInclude(M => M.Plan)
                .FirstOrDefaultAsync(M => M.Id == id, ct);
        }

        public new async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            if (!tracking)
                return await _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct);

            return await _dbContext.Members.FirstOrDefaultAsync(predicate, ct);
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return _dbContext.Members
                .AsNoTracking()
                .Where(M => M.Id == memberId)
                .Select(M => M.Photo)
                .FirstOrDefaultAsync(ct);
        }
    }
}
