namespace Application.Common.Results
{
    public class Result<T>
    {
        public bool IsSuccess { get; init; }
        public T? Value { get; init; }
        public List<string>? Errors { get; init; }
        public int StatusCode { get; init; }

        private Result(bool isSuccess, T? value, List<string>? errors, int statusCode)
        {
            IsSuccess = isSuccess;
            Value = value;
            Errors = errors;
            StatusCode = statusCode;
        }

        public static Result<T> Success(T value, int statusCode = 200)
            => new(true, value, null, statusCode);

        public static Result<T> Failure(int statusCode, params string[] errors)
            => new(false, default, errors.ToList(), statusCode);

        public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<List<string>, TResult> onFailure) =>
            IsSuccess ? onSuccess(Value!) : onFailure(Errors ?? new List<string>());
    }

    public class Result
    {
        public bool IsSuccess { get; init; }
        public List<string>? Errors { get; init; }
        public int StatusCode { get; init; }

        private Result(bool isSuccess, List<string>? errors, int statusCode)
        {
            IsSuccess = isSuccess;
            Errors = errors;
            StatusCode = statusCode;
        }

        public static Result Success(int statusCode = 200)
            => new(true, null, statusCode);

        public static Result Failure(int statusCode, params string[] errors)
            => new(false, errors.ToList(), statusCode);
    }
}
