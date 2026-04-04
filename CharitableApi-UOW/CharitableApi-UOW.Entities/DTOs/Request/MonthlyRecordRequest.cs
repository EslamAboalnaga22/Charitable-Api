using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.DTOs.Request
{
    public class MonthlyRecordRequest
    {
        public int MemberId { get; set; }
        public Month Month { get; set; }
        public int Year { get; set; }
        public decimal Amount { get; set; }
    }
}
