using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.DTOs.Response
{
    public class SupportDetails
    {
        public int Id { get; set; }
        public string BenefitName { get; set; } = string.Empty;
        public IEnumerable<MonthlySupportDetails> MonthlySupports { get; set; } = [];
    }
}
