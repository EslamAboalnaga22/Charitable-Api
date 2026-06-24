namespace CheritableApi_CleanArch_CQRS_JWT.Core.Response
{
    public class MonthlySupportDetails
    {
        public int Id { get; set; }
        public int SupportId { get; set; } 
        public string SupportName { get; set; } = string.Empty;
        public int MonthAsNumber { get; set; }
        public string Month { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Amount { get; set; }
    }
}
