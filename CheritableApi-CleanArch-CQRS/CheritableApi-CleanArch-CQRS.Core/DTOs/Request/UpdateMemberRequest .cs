using Microsoft.AspNetCore.Http;

namespace CheritableApi_CleanArch_CQRS.Core.Request
{
    public class UpdateMemberRequest
    {
        public string Name { get; set; } = string.Empty;
        public int FamilyId { get; set; }
        public IFormFile? Photo { get; set; }
    }
}
