using CheritableApi_CleanArch_CQRS_JWT.Core.Response;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Request
{
    public class MonthlySupportRequest
    {
        public int SupportId { get; set; }
        public string SupportName { get; set; } = string.Empty;
        public IEnumerable<SupportDetails> Supports = [];
        public Month Month { get; set; }
        public IEnumerable<Month> Months = [];
        public int Year { get; set; }
        public decimal Amount { get; set; }
    }
}
