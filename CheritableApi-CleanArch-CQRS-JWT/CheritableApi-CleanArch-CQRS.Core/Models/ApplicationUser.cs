using CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy;
using Microsoft.AspNetCore.Identity;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Models
{
    public class ApplicationUser:IdentityUser<int>
    {
        //public int Id { get; set; }
        //public string Name { get; set; } = string.Empty;

        //public string FirstName { get; set; } = string.Empty;
        //public string LastName { get; set; } = string.Empty;
        public string? Image { get; set; } = string.Empty;
        public int FamilyId { get; set; }
        public virtual Family? Family { get; set; }
        public virtual ICollection<MonthlyRecord> MonthlyRecords { get; set; } = [];

        public List<RefreshToken>? RefreshTokens { get; set; } = [];
    }
}
