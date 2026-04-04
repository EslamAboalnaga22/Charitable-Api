using Microsoft.AspNetCore.Http;

namespace CheritableApi_CleanArch_CQRS.Core.Request
{
    public class UpdateFamilyRequest
    {
        public string Name { get; set; } = string.Empty;
        public IFormFile? Photo { get; set; }
    }
}
