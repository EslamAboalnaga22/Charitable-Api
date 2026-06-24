using CheritableApi_CleanArch_CQRS_JWT.Core.Attributes;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using CheritableApi_CleanArch_CQRS_JWT.Core.Settings;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Request
{
    public class UpdateUserRequest
    {
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Family")]
        public int FamilyId { get; set; }
        public IEnumerable<FamilyDetails> Families = [];

        public string? CurrentPhoto { get; set; }

        [AllowedExtenstions(FileSettings.AllowedExtensions)]
        [MaxFileSize(FileSettings.MaxFileSiezInBytes)]
        public IFormFile? Photo { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsUser { get; set; }
    }


}
