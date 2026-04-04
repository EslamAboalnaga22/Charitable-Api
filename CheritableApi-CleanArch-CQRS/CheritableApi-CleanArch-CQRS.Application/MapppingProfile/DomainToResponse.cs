using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Response;

namespace CheritableApi_CleanArch_CQRS.Application.MapppingProfile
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
