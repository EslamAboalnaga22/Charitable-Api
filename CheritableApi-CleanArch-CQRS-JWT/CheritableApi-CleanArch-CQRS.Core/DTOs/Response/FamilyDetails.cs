namespace CheritableApi_CleanArch_CQRS_JWT.Core.Response
{
    public class FamilyDetails
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string? Image { get; set; }
    }
}
