using CheritableApi_CleanArch_CQRS_JWT.Core.Attributes;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using CheritableApi_CleanArch_CQRS_JWT.Core.Settings;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;


namespace CheritableApi_CleanArch_CQRS_JWT.Core.Request
{
    public class CreateUserRequest
    {
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Family")]
        public int FamilyId { get; set; }
        public IEnumerable<FamilyDetails> Families = [];

        [AllowedExtenstions(FileSettings.AllowedExtensions)]
        [MaxFileSize(FileSettings.MaxFileSiezInBytes)]
        public int PhoneNumber {  get; set; }

        public string Password { get; set; } = string.Empty;

        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;

        public IFormFile Photo { get; set; }
    }
}
