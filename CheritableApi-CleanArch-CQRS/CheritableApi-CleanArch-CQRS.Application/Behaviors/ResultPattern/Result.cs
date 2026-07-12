using System.Text.Json.Serialization;

namespace CheritableApi_CleanArch_CQRS.Application.Behaviors.ResultPattern
{
    public class Result<T>
    {
        // keep existing private constructors and factory methods
        private Result(T value)
        {
            Value = value;
            Error = null;
        }
        private Result(Error error)
        {
            Value = default;
            Error = error;
        }

        // Add this public constructor so System.Text.Json can deserialize
        [JsonConstructor]
        public Result(T? Value, Error? Error)
        {
            this.Value = Value;
            this.Error = Error;
        }

        public T? Value { get; }
        public Error? Error { get; }
        public bool IsSuccess => Error is null;

        public static Result<T> Success(T value) => new(value);
        public static Result<T> Failure(Error error) => new(error);

        public TResult Map<TResult>(Func<T, TResult> onSuccess, Func<Error, TResult> onFailure)
        {
            return IsSuccess ? onSuccess(Value!) : onFailure(Error!);
        }
    }
}
