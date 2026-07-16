namespace CheritableApi_CleanArch_CQRS_JWT.Core.Response
{
    public class FinalReportDetails
    {
        public decimal DonationAmount { get; set; }
        public decimal ExpenseAmount { get; set; }
        public decimal MonthlySupportAmount { get; set; }
        public decimal MonthlyRecordAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public IEnumerable<(string Month, decimal Amount)> MonthlyTotals { get; set; } = [];
        public IEnumerable<(string FamilyName, decimal Amount)> FamiliesWithTotalAmount { get; set; } = [];
        public IEnumerable<(string Month, decimal Amount)> MonthlySupportTotals { get; set; } = [];
        public UserDetails UserDetails { get; set; } = new UserDetails();

    }
}
