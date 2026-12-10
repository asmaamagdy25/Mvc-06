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
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(null, ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships.OrderByDescending(M => M.StartDate));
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

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(createMembership.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;

            var member = await _memberRepository.GetByIdAsync(createMembership.MemberId, ct);
            if (member is null) return false;

            var hasCurrentMembership = await _membershipRepository.AnyAsync(M => M.MemberId == createMembership.MemberId && M.EndDate > DateTime.Now, ct);
            if (hasCurrentMembership) return false;

            var startDate = createMembership.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Today) return false;

            var membership = new Membership
            {
                MemberId = createMembership.MemberId,
                PlanId = createMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await _membershipRepository.AddAsync(membership, ct) > 0;
        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(M => M.MemberId == memberId && M.EndDate > DateTime.Now, ct);
            var membership = memberships.OrderBy(M => M.StartDate).FirstOrDefault();
            if (membership is null) return false;

            membership.EndDate = DateTime.Now;
            membership.UpdatedAt = DateTime.Now;

            return await _membershipRepository.UpdateAsync(ct) > 0;
        }
    }
}
