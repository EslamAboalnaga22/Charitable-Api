using Microsoft.AspNetCore.Http;

namespace CheritableApi_CleanArch_CQRS.Core.Request
{
    public class CreateFamilyRequest
    {
        public string Name { get; set; } = string.Empty;
        public required IFormFile Photo { get; set; }
    }
}
