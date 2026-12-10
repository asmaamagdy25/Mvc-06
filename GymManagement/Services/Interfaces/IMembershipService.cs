using GymManagement.ViewModels.Memberships;

namespace GymManagement.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetActivePlansAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersWithoutMembershipAsync(CancellationToken ct = default);

        Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default);

        Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default);
    }
}
