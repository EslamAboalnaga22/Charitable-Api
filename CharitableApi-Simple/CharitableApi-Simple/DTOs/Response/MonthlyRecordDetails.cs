using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.DTOs.Response
{
    public class MonthlyRecordDetails
    {
        public int Id { get; set; }
        public string Member { get; set; } = string.Empty;
        public string Month { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Amount { get; set; }
    }
}
