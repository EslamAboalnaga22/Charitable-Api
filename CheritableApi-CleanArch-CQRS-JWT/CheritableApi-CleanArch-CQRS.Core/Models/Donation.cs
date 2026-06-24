using System.Text.Json.Serialization;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Models
{
    public record Donation(DateTime? Date, decimal Amount)
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string DonorName { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
