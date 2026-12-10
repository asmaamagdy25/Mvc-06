using GymManagement.ViewModels.Memberships;

namespace GymManagement.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsWithPLanAndMemberAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);

        Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default);

        Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default);
    }
}
