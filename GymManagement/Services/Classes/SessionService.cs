using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Sessions;

namespace GymManagement.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;

        public SessionService(ISessionRepository sessionRepository, ITrainerRepository trainerRepository)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllWithTrainerAsync(null, ct);
            return sessions.OrderBy(S => S.StartDate).Select(ToViewModel);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(id, ct);
            return session is null ? null : ToViewModel(session);
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);

            return trainers
                .OrderBy(T => T.Name)
                .Select(T => new TrainerSelectListViewModel { Id = T.Id, Name = T.Name });
        }

        public async Task<string?> CreateSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            if (await _trainerRepository.GetByIdAsync(createSession.TrainerId, ct) is null)
                return "This trainer does not exist";

            if (await _sessionRepository.AnyOverlapAsync(createSession.TrainerId, createSession.StartDate, createSession.EndDate, null, ct))
                return "This trainer already has a session at that time";

            var session = new Session
            {
                Description = createSession.Description,
                TrainerId = createSession.TrainerId,
                Capacity = createSession.Capacity,
                StartDate = createSession.StartDate,
                EndDate = createSession.EndDate
            };

            return await _sessionRepository.AddAsync(session, ct) > 0 ? null : "Failed to schedule the session";
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null || GetStatus(session.StartDate, session.EndDate) != "Upcoming") return null;

            return new UpdateSessionViewModel
            {
                Description = session.Description,
                TrainerId = session.TrainerId,
                StartDate = session.StartDate,
                EndDate = session.EndDate
            };
        }

        public async Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null) return "Session not found";
            if (GetStatus(session.StartDate, session.EndDate) != "Upcoming") return "Only upcoming sessions can be edited";

            if (await _trainerRepository.GetByIdAsync(updateSession.TrainerId, ct) is null)
                return "This trainer does not exist";

            if (await _sessionRepository.AnyOverlapAsync(updateSession.TrainerId, updateSession.StartDate, updateSession.EndDate, id, ct))
                return "This trainer already has a session at that time";

            session.Description = updateSession.Description;
            session.TrainerId = updateSession.TrainerId;
            session.StartDate = updateSession.StartDate;
            session.EndDate = updateSession.EndDate;
            session.UpdatedAt = DateTime.Now;

            return await _sessionRepository.UpdateAsync(ct) > 0 ? null : "Failed to update the session";
        }

        public async Task<SessionViewModel?> GetSessionToDeleteAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdWithTrainerAsync(id, ct);
            if (session is null || GetStatus(session.StartDate, session.EndDate) == "Ongoing") return null;

            return ToViewModel(session);
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null || GetStatus(session.StartDate, session.EndDate) == "Ongoing") return false;

            return await _sessionRepository.RemoveAsync(session, ct) > 0;
        }

        private static SessionViewModel ToViewModel(Session session) => new()
        {
            Id = session.Id,
            Description = session.Description,
            TrainerName = session.Trainer.Name,
            Capacity = session.Capacity,
            StartDate = session.StartDate,
            EndDate = session.EndDate,
            Status = GetStatus(session.StartDate, session.EndDate)
        };

        private static string GetStatus(DateTime startDate, DateTime endDate)
            => startDate > DateTime.Now ? "Upcoming" : (endDate > DateTime.Now ? "Ongoing" : "Completed");
    }
}
