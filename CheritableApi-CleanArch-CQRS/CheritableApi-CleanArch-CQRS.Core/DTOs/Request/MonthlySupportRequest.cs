namespace CheritableApi_CleanArch_CQRS.Core.Request
{
    public class MonthlySupportRequest
    {
        public int SupportId { get; set; }
        public Month Month { get; set; }
        public int Year { get; set; }
        public decimal Amount { get; set; }
    }
}
