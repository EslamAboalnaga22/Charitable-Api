using CharitableApi_Simple.Models;

namespace CharitableApi_Simple.DTOs.Response
{
    public class MemberDetails
    {
        public int Id { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string FamilyName { get; set; } = string.Empty;
        public IEnumerable<MonthlyRecordDetails> MonthlyRecords { get; set; } = [];
    }
}
