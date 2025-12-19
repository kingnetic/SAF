namespace SAF.Application.Common;

public class Result
{
    public bool IsSuccess { get; init; }
    public string? Error { get; init; }

    public static Result Success() => new() { IsSuccess = true };
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);
    public static Result Failure(string error) => new() { Error = error };
}

public class Result<T> : Result
{
    public T? Value { get; init; }

    public static Result<T> Success(T value) =>
        new() { IsSuccess = true, Value = value };

    public static new Result<T> Failure(string error) =>
        new() { Error = error };
}
