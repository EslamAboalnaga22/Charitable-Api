namespace CheritableApi_CleanArch_CQRS_JWT.Core.Response
{
    public class SupportDetails
    {
        public int Id { get; set; }
        public string BenefitName { get; set; } = string.Empty;
        public IEnumerable<MonthlySupportDetails> MonthlySupports { get; set; } = [];
    }
}
