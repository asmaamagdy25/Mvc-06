using AutoMapper;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Members;

namespace GymManagement.Services.Classes
{
    public class MemberService : IMemberService
    {
        private const string MembersFolder = "MembersPictures";

        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;

        public MemberService(
            IMemberRepository memberRepository,
            IMembershipRepository membershipRepository,
            IAttachmentService attachmentService,
            IMapper mapper
            )
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null) return null;

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, ct: ct);
            if (member is null) return null;

            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(M => M.Email == createMember.Email, ct) || await _memberRepository.AnyAsync(M => M.Phone == createMember.Phone, ct)) return false;

            using var stream = createMember.PhotoFile.OpenReadStream();

            var photoName = await _attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, MembersFolder, ct);
            if (photoName is null) return false;

            var member = _mapper.Map<Member>(createMember);
            member.Photo = photoName;

            var result = await _memberRepository.AddAsync(member, ct) > 0;

            if (!result) _attachmentService.Delete(photoName, MembersFolder);

            return result;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null) return false;

            if (await _memberRepository.AnyAsync(M => M.Email == updateMember.Email && M.Id != id, ct)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == updateMember.Phone && M.Id != id, ct)) return false;

            _mapper.Map(updateMember, member);

            return await _memberRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(M => M.Id == id, true, ct);
            if (member is null) return false;

            var flag = await _membershipRepository.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            var result = await _memberRepository.RemoveAsync(member, ct) > 0;

            if (result && member.Photo is not null)
                _attachmentService.Delete(member.Photo, MembersFolder);

            return result;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _memberRepository.GetPhotoAsync(memberId, ct);
        }
    }
}
