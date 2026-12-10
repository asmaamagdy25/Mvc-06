using GymManagement.ViewModels.Sessions;

namespace GymManagement.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersAsync(CancellationToken ct = default);
        Task<string?> CreateSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);
        Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionToDeleteAsync(int id, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}
