using Microsoft.AspNetCore.Http;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Request
{
    public class CreateFamilyRequest
    {
        public string Name { get; set; } = string.Empty;
        public IFormFile? Photo { get; set; }
    }
}
