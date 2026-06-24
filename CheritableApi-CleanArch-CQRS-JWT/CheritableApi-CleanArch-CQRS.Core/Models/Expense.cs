using System.Text.Json.Serialization;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Models
{
    public record Expense(DateTime? Date, decimal Amount)
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
