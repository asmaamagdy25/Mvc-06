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

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsWithPLanAndMemberAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(null, ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships.OrderByDescending(M => M.StartDate));
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans.Where(P => P.IsActive));
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var currentMemberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(M => M.EndDate > DateTime.Now, ct);

            var busyMembers = currentMemberships.Select(M => M.MemberId).ToHashSet();

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members.Where(M => !busyMembers.Contains(M.Id)));
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(M => M.Id == createMembership.MemberId, ct)) return false;

            var plan = await _planRepository.GetByIdAsync(createMembership.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;

            var startDate = createMembership.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now.Date) return false;

            var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(createMembership.MemberId, DateTime.Now, ct);
            if (latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;

            var membership = new Membership()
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
            var membership = await _membershipRepository.FirstOrDefaultAsync(Mp => Mp.MemberId == memberId && Mp.EndDate > DateTime.Now, true, ct);
            if (membership is null) return false;

            if (membership.StartDate > DateTime.Now)
                return await _membershipRepository.RemoveAsync(membership, ct) > 0;

            membership.EndDate = DateTime.Now;
            membership.UpdatedAt = DateTime.Now;

            return await _membershipRepository.UpdateAsync(ct) > 0;
        }

    }
}
