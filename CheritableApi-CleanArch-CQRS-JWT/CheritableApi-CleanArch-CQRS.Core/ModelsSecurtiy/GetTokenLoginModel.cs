using System.ComponentModel.DataAnnotations;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy
{
    public class GetTokenLoginModel
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
