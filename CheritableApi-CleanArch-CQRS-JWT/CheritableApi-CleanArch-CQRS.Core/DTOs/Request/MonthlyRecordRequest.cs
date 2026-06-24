using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using System.ComponentModel.DataAnnotations;

namespace CheritableApi_CleanArch_CQRS_JWT.Core.Request
{
    public class MonthlyRecordRequest
    {
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public IEnumerable<UserDetails> Members = [];
        public Month Month { get; set; }
        public IEnumerable<Month> Months = [];
        public int Year { get; set; }
        public decimal Amount { get; set; } = 0;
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
