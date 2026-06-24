namespace CheritableApi_CleanArch_CQRS.Core.Request
{
    public class MonthlyRecordRequest
    {
        public int? MemberId { get; set; }
        public Month? Month { get; set; }
        public int? Year { get; set; }
        public decimal? Amount { get; set; }
    }

    public enum Month
    {
        January = 1,
        February = 2,
        March = 3,
        April = 4,
        May = 5,
        June = 6,
        July = 7,
        August = 8,
        September = 9,
        October = 10,
        November = 11,
        December = 12
    }
}
