using GymManagement.Entities;
using System.Linq.Expressions;

namespace GymManagement.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default);
        Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default);
        Task<bool> AnyOverlapAsync(int trainerId, DateTime startDate, DateTime endDate, int? sessionId = null, CancellationToken ct = default);
    }
}
