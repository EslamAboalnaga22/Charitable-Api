using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.DTOs.Request
{
    public class MonthlySupportRequest
    {
        public int SupportId { get; set; }
        public Month Month { get; set; }
        public int Year { get; set; }
        public decimal Amount { get; set; }
    }
}
