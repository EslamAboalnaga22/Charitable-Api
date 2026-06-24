using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.DTOs
{
    public class JWT
    {
        public const string Name = "JWT";
        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public double DurationInDays { get; set; }
    }
}
