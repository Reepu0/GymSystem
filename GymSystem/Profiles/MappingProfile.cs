using AutoMapper;
using GymSystem.Entities;
using GymSystem.ViewModels.Members;

namespace GymSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber}, {src.Address.City}, {src.Address.Street}"))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(s => s.MemberShips.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate, o => o.MapFrom(s => s.MemberShips.Any()
                                                       ? s.MemberShips.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate, o => o.MapFrom(s => s.MemberShips.Any()
                                                       ? s.MemberShips.First().EndDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipStatus, o => o.Ignore());
        }
    }
}
