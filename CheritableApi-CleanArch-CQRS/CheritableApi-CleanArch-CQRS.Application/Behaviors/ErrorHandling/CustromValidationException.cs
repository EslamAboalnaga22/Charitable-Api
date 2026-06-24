namespace CheritableApi_CleanArch_CQRS.Application.Behaviors.ErrorHandling
{
    public class CustromValidationException(IReadOnlyDictionary<string, string[]> errors) : Exception("Wrong validation")
    {
        public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
    }
}
