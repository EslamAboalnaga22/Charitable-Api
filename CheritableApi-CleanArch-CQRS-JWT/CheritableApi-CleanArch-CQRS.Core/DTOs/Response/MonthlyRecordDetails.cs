namespace CheritableApi_CleanArch_CQRS_JWT.Core.Response
{
    public class MonthlyRecordDetails
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string Member { get; set; } = string.Empty;
        public int MonthAsNumber { get; set; } 
        public string Month { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Amount { get; set; }
    }

}
