using AutoMapper;
using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.DTOs.Response;
using CharitableApi_Simple.Models;
using CharitableApi_UOW.Entities.DbSets;

namespace CharitableApi_UOW.MappingProfile
{
    public class RequestToDomain : Profile
    {
        public RequestToDomain()
        {
            // ( Source , Destination )

            CreateMap<FamilyRequest, Family>();


            CreateMap<MemberRequest, Member>();


            CreateMap<MonthlyRecordRequest, MonthlyRecord>();


            CreateMap<MonthlySupportRequest, MonthlySupport>();


            CreateMap<SupportRequest, Support>();
        }
    }
}
