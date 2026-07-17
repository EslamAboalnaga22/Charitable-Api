namespace Retry_CircuitBreaker_Using_Polly.Dto
{
    public class MonthlyRecordDto
    {    
        public int Id { get; set; }
        public string Member { get; set; }  = string.Empty;
        public string Month { get; set; }  = string.Empty;
        public decimal Year { get; set; }  
        public decimal Amount { get; set; }  

    }
}
