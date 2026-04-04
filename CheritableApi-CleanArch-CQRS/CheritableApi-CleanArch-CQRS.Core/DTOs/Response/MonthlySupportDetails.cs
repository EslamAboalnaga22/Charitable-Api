namespace CheritableApi_CleanArch_CQRS.Core.Response
{
    public class MonthlySupportDetails
    {
        public int Id { get; set; }
        public string SupportName { get; set; } = string.Empty;
        public string Month { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Amount { get; set; }
    }
}
