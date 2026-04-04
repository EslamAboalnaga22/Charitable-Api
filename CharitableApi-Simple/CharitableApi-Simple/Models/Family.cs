namespace CharitableApi_Simple.Models
{
    public class Family
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Member> Members { get; set; } = [];
    }
}
