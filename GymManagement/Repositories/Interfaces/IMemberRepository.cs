using GymManagement.Entities;
using System.Linq.Expressions;

namespace GymManagement.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        new Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default);

        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
