using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Request
{
    public class UpdateFamilyRequest
    {
        [Required]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;
        public IFormFile? Photo { get; set; }
    }
}
