using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.DTOs.Response;
using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.MappingProfile
{
    public class MonthlyRecordMapping
    {
        public static MonthlyRecordDetails MapToDto(MonthlyRecord contentDto)
        {
            if (contentDto is null)
                return null;

            return new MonthlyRecordDetails
            {
                Id = contentDto.Id,
                Member = contentDto.Member.Name,
                Month = contentDto.Month.ToString(),
                Year = contentDto.Year,
                Amount = contentDto.Amount,
            };
        }

        public static MonthlyRecord MapToEntity(MonthlyRecordRequest contentDto)
        {
            if (contentDto is null)
                return null;

            return new MonthlyRecord
            {
                MemberId = contentDto.MemberId,
                Month = contentDto.Month,
                Year = contentDto.Year,
                Amount = contentDto.Amount,
            };

        }
    }
}
