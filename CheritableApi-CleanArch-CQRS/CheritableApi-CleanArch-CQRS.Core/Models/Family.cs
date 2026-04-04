namespace CheritableApi_CleanArch_CQRS.Core.Models
{
    public class Family
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public required byte[] Image { get; set; }
        public virtual ICollection<Member> Members { get; set; } = [];
    }
}
