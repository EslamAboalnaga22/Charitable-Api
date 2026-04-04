namespace CheritableApi_CleanArch_CQRS.Core.Models
{
    public class MonthlySupport
    {
        public int Id{ get; set; }
        public int SupportId { get; set; }
        public Month Month { get; set; }
        public int Year { get; set; }
        public decimal Amount { get; set; } 
        public virtual Support? Support { get; set; }
    }
}
