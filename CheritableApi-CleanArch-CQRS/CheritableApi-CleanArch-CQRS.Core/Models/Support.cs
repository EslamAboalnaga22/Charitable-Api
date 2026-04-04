namespace CheritableApi_CleanArch_CQRS.Core.Models
{
    public class Support
    {
        public int Id { get; set; }
        public string BenefitName { get; set; } = string.Empty;
        public virtual ICollection<MonthlySupport> MonthlySupports { get; set; } = [];
    }
}
