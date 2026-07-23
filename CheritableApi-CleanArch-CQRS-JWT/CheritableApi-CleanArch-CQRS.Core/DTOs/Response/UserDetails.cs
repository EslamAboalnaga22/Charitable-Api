namespace CheritableApi_CleanArch_CQRS_JWT.Core.Response
{
    public class UserDetails
    {
        public int Id { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public int FamilyId { get; set; } 
        public string FamilyName { get; set; } = string.Empty;
        public decimal UsersPages { get; set; }
        public IEnumerable<MonthlyRecordDetails> MonthlyRecords { get; set; } = [];
        public IEnumerable<FamilyDetails?> Families { get; set; } = [];
    }
}
