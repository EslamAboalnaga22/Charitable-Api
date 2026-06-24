using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.MapppingProfile
{
    public class RequestToDomain : Profile
    {
        public RequestToDomain()
        {
            // ( Source , Destination )

            CreateMap<CreateFamilyRequest, Family>()
                .ForMember(src => src.Image, opt => opt.Ignore());

            CreateMap<UpdateFamilyRequest, Family>()
                .ForMember(src => src.Image, opt => opt.Ignore());


            CreateMap<CreateUserRequest, ApplicationUser>()
                 .ForMember(
                    dest => dest.UserName,
                    opt => opt.MapFrom(src => src.Name))
                 .ForMember(src => src.Image, opt => opt.Ignore());

            CreateMap<UpdateUserRequest, ApplicationUser>()
                  .ForMember(
                    dest => dest.UserName,
                    opt => opt.MapFrom(src => src.Name))
                 .ForMember(src => src.Image, opt => opt.Ignore()); 


            CreateMap<MonthlyRecordRequest, MonthlyRecord>();

            
            CreateMap<SupportRequest, Support>();


            CreateMap<MonthlySupportRequest, MonthlySupport>();
        }
    }
}
