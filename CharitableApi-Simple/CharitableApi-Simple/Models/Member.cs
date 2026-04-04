namespace CharitableApi_Simple.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int FamilyId { get; set; }
        public Family? Family { get; set; }
        public ICollection<MonthlyRecord> MonthlyRecords { get; set; } = [];
    }
}
