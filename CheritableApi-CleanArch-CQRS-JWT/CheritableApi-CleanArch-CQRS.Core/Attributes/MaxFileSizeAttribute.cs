using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Attributes
{
    public class MaxFileSizeAttribute(int maxFileSize) : ValidationAttribute
    {
        private readonly int maxFileSize = maxFileSize;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;

            if (file is not null)
            {
                if (file.Length > maxFileSize)
                    return new ValidationResult($"Max Allowd Size is {maxFileSize}B = 1MB");
            }

            return ValidationResult.Success;
        }
    }
}
