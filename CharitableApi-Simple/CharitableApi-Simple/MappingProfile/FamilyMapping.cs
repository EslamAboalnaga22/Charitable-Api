using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.DTOs.Response;
using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.MappingProfile
{
    public class FamilyMapping
    {
        public static FamilyDetails MapToDto(Family contentDto)
        {
            if (contentDto is null)
                return null;

            return new FamilyDetails
            {
                Id = contentDto.Id,
                Name = contentDto.Name,
            };
        }
        public static Family MapToEntity(FamilyRequest contentDto)
        {
            if (contentDto is null)
                return null;

            return new Family
            {
                Name = contentDto.Name,
            };
        }
    }
}
