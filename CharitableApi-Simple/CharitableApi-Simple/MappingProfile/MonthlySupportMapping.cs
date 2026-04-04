using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.DTOs.Response;
using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.MappingProfile
{
    public class MonthlySupportMapping
    {
        public static MonthlySupportDetails MapToDto(MonthlySupport contentDto)
        {
            if (contentDto is null)
                return null;

            return new MonthlySupportDetails
            {
                Id = contentDto.Id,
                SupportName = contentDto.Support.BenefitName,
                Month = contentDto.Month.ToString(),
                Year = contentDto.Year,
                Amount = contentDto.Amount,
            };
        }

        public static MonthlySupport MapToEntity(MonthlySupportRequest contentDto)
        {
            if (contentDto is null)
                return null;

            return new MonthlySupport
            {
                SupportId = contentDto.SupportId,
                Month = contentDto.Month,
                Year = contentDto.Year,
                Amount = contentDto.Amount,
            };
        }
    }
}
