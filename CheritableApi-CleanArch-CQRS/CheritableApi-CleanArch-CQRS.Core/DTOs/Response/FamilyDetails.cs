namespace CheritableApi_CleanArch_CQRS.Core.Response
{
    public class FamilyDetails
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public required byte[] Image { get; set; }
    }
}
