using Microsoft.EntityFrameworkCore;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy
{
    [Owned]
    public class RefreshToken
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpireOn { get; set; }
        public bool IsExpired => DateTime.UtcNow > ExpireOn;
        public DateTime CreateOn { get; set; }
        public DateTime RevokedOn { get; set; }
        public bool IsActive => RevokedOn == null && !IsExpired;
    }
}
