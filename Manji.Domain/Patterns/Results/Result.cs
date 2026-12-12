namespace Manji.Domain.Patterns.Results
{
    public record Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error Error => IsSuccess ? throw new InvalidOperationException("The error of a successful result cannot be accessed.") : field;

        protected internal Result(bool isSuccess, Error error)
        {
            if (isSuccess && error != default)
                throw new InvalidOperationException("A successful result cannot have an error.");

            if (!isSuccess && error == default)
                throw new InvalidOperationException("A failure result must have an error.");

            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new(true, default);
        public static Result<T> Success<T>(T value) => new(value, true, default);

        public static Result Failure(Error error) => new(false, error);
        public static Result<T> Failure<T>(Error error) => new(default, false, error);

        public static implicit operator Result(Error error) => Failure(error);
    }

    public record Result<T> : Result
    {
        private readonly T? _value;

        public T Value => IsFailure ? throw new InvalidOperationException("The value of a failure result cannot be accessed.") : _value!;

        protected internal Result(T? value, bool isSuccess, Error error) : base(isSuccess, error)
        {
            _value = value;
        }

        public static implicit operator Result<T>(T value) => Success(value);
        public static implicit operator Result<T>(Error error) => Failure<T>(error);
    }
}
