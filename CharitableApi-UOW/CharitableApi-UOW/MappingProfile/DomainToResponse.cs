using AutoMapper;
using CharitableApi_Simple.DTOs.Response;
using CharitableApi_Simple.Models;
using CharitableApi_UOW.Entities.DbSets;

namespace CharitableApi_UOW.MappingProfile
{
    public class DomainToResponse : Profile
    {
        public DomainToResponse()
        {
            // ( Source , Destination )

            CreateMap<Family, FamilyDetails>();


            CreateMap<Member, MemberDetails>()
                .ForMember(
                    dest => dest.MemberName,
                    opt => opt.MapFrom(src => src.Name))
                .ForMember(
                    dest => dest.FamilyName,
                    opt => opt.MapFrom(src => src.Family!.Name));


            CreateMap<MonthlyRecord, MonthlyRecordDetails>()
                .ForMember(
                    dest => dest.Member,
                    opt => opt.MapFrom(src => src.Member!.Name))
                .ForMember(
                    dest => dest.Month,
                    opt => opt.MapFrom(src => src.Month.ToString()));


            CreateMap<MonthlySupport, MonthlySupportDetails>()
                .ForMember(
                    dest => dest.SupportName,
                    opt => opt.MapFrom(src => src.Support!.BenefitName))
                .ForMember(
                    dest => dest.Month,
                    opt => opt.MapFrom(src => src.Month.ToString()));

            CreateMap<Support, SupportDetails>();
        }
    }
}
