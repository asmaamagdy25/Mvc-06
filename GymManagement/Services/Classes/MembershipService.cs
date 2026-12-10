using AutoMapper;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Memberships;

namespace GymManagement.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public MembershipService(
            IMembershipRepository membershipRepository,
            IMemberRepository memberRepository,
            IPlanRepository planRepository,
            IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(M => M.EndDate > DateTime.Now, ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetActivePlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            return plans
                .Where(P => P.IsActive)
                .Select(P => new PlanSelectListViewModel { Id = P.Id, Name = P.Name });
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersWithoutMembershipAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var currentMemberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(M => M.EndDate > DateTime.Now, ct);

            var busyMembers = currentMemberships.Select(M => M.MemberId).ToHashSet();

            return members
                .Where(M => !busyMembers.Contains(M.Id))
                .Select(M => new MemberSelectListViewModel { Id = M.Id, Name = M.Name });
        }
    }
}
