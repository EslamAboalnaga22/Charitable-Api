using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Attributes
{
    public class AllowedExtenstionsAttribute(string allowedExtensitons) : ValidationAttribute
    {
        private readonly string allowedExtensitons = allowedExtensitons;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;

            if (file is not null)
            {
                var extension = Path.GetExtension(file.FileName);

                var isAllowed = allowedExtensitons.Split(',').Contains(extension, StringComparer.OrdinalIgnoreCase);

                if (!isAllowed)
                    return new ValidationResult($"Only {allowedExtensitons} ared Allowed");

            }

            return ValidationResult.Success;
        }
    }
}
