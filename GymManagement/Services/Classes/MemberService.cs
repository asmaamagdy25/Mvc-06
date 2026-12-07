using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Members;

namespace GymManagement.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;

        public MemberService(IMemberRepository memberRepository, IMembershipRepository membershipRepository)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, ct: ct);
            if (member is null) return null;

            var memberViewModel = new UpdateMemberViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuildingNumber.ToString(),
                Street = member.Address.Street,
                City = member.Address.City
            };

            return memberViewModel;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var memberViewModels = members.Select(m => new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null) return null;

            var memberViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            };

            var membership = member.Memberships
                .Where(ms => ms.EndDate > DateTime.Now)
                .OrderBy(ms => ms.StartDate)
                .FirstOrDefault();

            if (membership is not null)
            {
                memberViewModel.PlanName = membership.Plan.Name;
                memberViewModel.MembershipStatus = membership.StartDate > DateTime.Now ? "Upcoming" : "Active";
                memberViewModel.MembershipStartDate = membership.StartDate.ToString("dd MMM yyyy");
                memberViewModel.MembershipEndDate = membership.EndDate.ToString("dd MMM yyyy");
            }

            return memberViewModel;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(m => m.Email == createMember.Email, ct)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == createMember.Phone, ct)) return false;

            var member = new Member()
            {
                Name = createMember.Name,
                Email = createMember.Email,
                Phone = createMember.Phone,
                DateOfBirth = createMember.DateOfBirth,
                Gender = createMember.Gender,
                Address = new Address() { BuildingNumber = createMember.BuildingNumber, Street = createMember.Street, City = createMember.City }
            };

            return await _memberRepository.AddAsync(member, ct) > 0;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null) return false;

            if (await _memberRepository.AnyAsync(M => M.Email == updateMember.Email && M.Id != id, ct)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == updateMember.Phone && M.Id != id, ct)) return false;

            member.Email = updateMember.Email;
            member.Phone = updateMember.Phone;
            member.Address.BuildingNumber = int.Parse(updateMember.BuildingNumber);
            member.Address.Street = updateMember.Street;
            member.Address.City = updateMember.City;

            return await _memberRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null) return false;

            var flag = await _membershipRepository.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }
    }
}
