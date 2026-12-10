using AutoMapper;
using GymManagement.Entities;
using GymManagement.ViewModels.Members;
using GymManagement.ViewModels.Memberships;

namespace GymManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Member, MemberViewModel>();

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.City}"))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(S => S.DateOfBirth.ToString()))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Memberships.Where(M => M.EndDate > DateTime.Now).OrderBy(M => M.StartDate).Select(M => M.Plan.Name).FirstOrDefault()))
                .ForMember(D => D.MembershipStatus, opt => opt.MapFrom(S => S.Memberships.Where(M => M.EndDate > DateTime.Now).OrderBy(M => M.StartDate).Select(M => M.StartDate > DateTime.Now ? "Upcoming" : "Active").FirstOrDefault()))
                .ForMember(D => D.MembershipStartDate, opt => opt.MapFrom(S => S.Memberships.Where(M => M.EndDate > DateTime.Now).OrderBy(M => M.StartDate).Select(M => M.StartDate.ToString("dd MMM yyyy")).FirstOrDefault()))
                .ForMember(D => D.MembershipEndDate, opt => opt.MapFrom(S => S.Memberships.Where(M => M.EndDate > DateTime.Now).OrderBy(M => M.StartDate).Select(M => M.EndDate.ToString("dd MMM yyyy")).FirstOrDefault()));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address
                {
                    BuildingNumber = S.BuildingNumber,
                    Street = S.Street,
                    City = S.City
                }));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .ForMember(D => D.Address, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = int.TryParse(src.BuildingNumber, out var buildingNumber) ? buildingNumber : 0;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                });

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();

            CreateMap<Membership, MembershipViewModel>()
                .ForMember(D => D.MemberId, opt => opt.MapFrom(S => S.MemberId))
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plan.Name))
                .ForMember(D => D.Status, opt => opt.MapFrom(S => S.StartDate > DateTime.Now ? "Upcoming" : (S.EndDate > DateTime.Now ? "Active" : "Expired")));
        }
    }
}
