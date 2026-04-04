using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Core.DTOs
{
    public class AutoMapperConfig
    {
        public const string Key = "AutoMapperConfig";

        public string SigningKey { get; set; } = string.Empty;
    }
}
