using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.DTOs.Response;
using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.MappingProfile
{
    public class MemberMapping
    {
        public static MemberDetails MapToDto(Member contentDto)
        {
            if (contentDto is null)
                return null;

            return new MemberDetails
            {
                Id = contentDto.Id,
                MemberName = contentDto.Name,
                FamilyName = contentDto.Family.Name,
                MonthlyRecords = [.. contentDto.MonthlyRecords.Where(x => x.MemberId == contentDto.Id)
                                .Select(x => new MonthlyRecordDetails
                                {
                                    Id = x.Id,
                                    Member = contentDto.Name,
                                    Month = x.Month.ToString(),
                                    Year = x.Year,
                                    Amount  = x.Amount,
                                })]

            };
        }
        public static Member MapToEntity(MemberRequest contentDto)
        {
            if (contentDto is null)
                return null;

            return new Member
            {
                Name = contentDto.Name,
                FamilyId = contentDto.FamilyId
            };
        }
    }
}
