using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Request;

namespace CheritableApi_CleanArch_CQRS.Application.MapppingProfile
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


            CreateMap<CreateMemberRequest, Member>()
                 .ForMember(src => src.Image, opt => opt.Ignore());

            CreateMap<UpdateMemberRequest, Member>()
                 .ForMember(src => src.Image, opt => opt.Ignore()); 


            CreateMap<MonthlyRecordRequest, MonthlyRecord>();


            CreateMap<MonthlySupportRequest, MonthlySupport>();


            CreateMap<SupportRequest, Support>();
        }
    }
}
