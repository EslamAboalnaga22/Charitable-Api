using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy
{
    public class AuthModel
    {
        public string Message { get; set;  } = string.Empty;
        public bool IsAuthenticated { get; set;  }
        public string UserName { get; set;  } = string.Empty;
        public string Email { get; set;  } = string.Empty;
        public List<string> Roles { get; set; } = [];
        public string Token { get; set; } = string.Empty;
        [JsonIgnore]
        public string? RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpiration { get; set;  }
    }
}
