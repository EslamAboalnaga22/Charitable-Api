using Microsoft.AspNetCore.Http;

namespace CheritableApi_CleanArch_CQRS.Core.Request
{
    public class CreateMemberRequest
    {
        public string Name { get; set; } = string.Empty;
        public int FamilyId { get; set; }
        public required IFormFile Photo { get; set; }
    }
}
