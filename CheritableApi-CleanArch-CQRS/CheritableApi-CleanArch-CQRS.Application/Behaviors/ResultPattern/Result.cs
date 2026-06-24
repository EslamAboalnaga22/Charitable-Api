using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Application.Behaviors.ResultPattern
{
    public class Result<T>
    {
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
