namespace Retry_CircuitBreaker_Using_Polly.Dto
{
    public class CreateMonthlyRecordDto
    {
        public int MemberId { get; set;  }
        public int Month { get; set; }
        public decimal Year { get; set; }
        public decimal Amount { get; set; }
    }
}
