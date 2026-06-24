namespace CheritableApi_CleanArch_CQRS_JWT.Core.Models
{
    public class Support
    {
        public int Id { get; set; }
        public string BenefitName { get; set; } = string.Empty;
        public virtual ICollection<MonthlySupport> MonthlySupports { get; set; } = [];
    }
}
