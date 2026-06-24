using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.MapppingProfile
{
    public class DomainToResponse : Profile
    {
        public DomainToResponse()
        {
            // ( Source , Destination )

            CreateMap<Family, FamilyDetails>();


            CreateMap<ApplicationUser, UserDetails>()
                .ForMember(
                    dest => dest.MemberName,
                    opt => opt.MapFrom(src => src.UserName))
                .ForMember(
                    dest => dest.FamilyName,
                    opt => opt.MapFrom(src => src.Family!.Name));


            CreateMap<MonthlyRecord, MonthlyRecordDetails>()
                .ForMember(
                    dest => dest.Member,
                    opt => opt.MapFrom(src => src.ApplicationUser!.UserName))
                .ForMember(
                    dest => dest.Month,
                    opt => opt.MapFrom(src => src.Month.ToString()))
                .ForMember(
                    dest => dest.MonthAsNumber,
                    opt => opt.MapFrom(src => src.Month));


            CreateMap<Support, SupportDetails>();

            CreateMap<MonthlySupport, MonthlySupportDetails>()
                .ForMember(
                    dest => dest.SupportName,
                    opt => opt.MapFrom(src => src.Support!.BenefitName))
                .ForMember(
                    dest => dest.Month,
                    opt => opt.MapFrom(src => src.Month.ToString()))
                .ForMember(
                    dest => dest.MonthAsNumber,
                    opt => opt.MapFrom(src => src.Month));

        }
    }
}
