using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.DTOs.Response;
using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.MappingProfile
{
    public class SupportMapping
    {
        public static SupportDetails MapToDto(Support contentDto)
        {
            if (contentDto is null)
                return null;

            return new SupportDetails
            {
                Id = contentDto.Id,
                BenefitName = contentDto.BenefitName,
                MonthlySupports = [.. contentDto.MonthlySupports.Where(x => x.SupportId == contentDto.Id)
                                .Select(x => new MonthlySupportDetails
                                {
                                    Id = x.Id,
                                    SupportName = contentDto.BenefitName,
                                    Month = x.Month.ToString(),
                                    Year = x.Year,
                                    Amount  = x.Amount,
                                })]

            };
        }
        public static Support MapToEntity(SupportRequest contentDto)
        {
            if (contentDto is null)
                return null;

            return new Support
            {
                BenefitName = contentDto.BenefitName,
            };
        }
    }
}
