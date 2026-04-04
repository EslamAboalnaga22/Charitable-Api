namespace CheritableApi_CleanArch_CQRS.Core.Response
{
    public class MemberDetails
    {
        public int Id { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string FamilyName { get; set; } = string.Empty;
        public IEnumerable<MonthlyRecordDetails> MonthlyRecords { get; set; } = [];
    }
}
