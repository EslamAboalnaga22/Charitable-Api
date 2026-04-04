using CharitableApi_UOW.Entities.DbSets;

namespace CharitableApi_Simple.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int FamilyId { get; set; }
        public virtual Family? Family { get; set; }
        public virtual ICollection<MonthlyRecord> MonthlyRecords { get; set; } = [];
    }
}
