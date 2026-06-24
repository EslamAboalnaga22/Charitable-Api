namespace CheritableApi_CleanArch_CQRS_JWT.Core.Models
{
    public class Family
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Image { get; set; }
        public virtual ICollection<ApplicationUser> ApplicationUsers { get; set; } = [];
    }
}
