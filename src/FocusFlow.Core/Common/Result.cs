namespace FocusFlow.Core.Common;

/// <summary>
/// Represents the result of an operation, with success/failure state, value, and error message.
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string? Error { get; }

    protected Result(bool isSuccess, string? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, null);

    public static Result Failure(string error) => new(false, error);

    override public string ToString() => IsSuccess ? "Success" : $"Failure: {Error}";
}

public class Result<T> : Result
{
    public T? Value { get; }

    protected Result(bool isSuccess, T? value, string? error) : base(isSuccess, error) => Value = value;

    public static Result<T> Success(T value) => new(true, value, default);

    public static new Result<T> Failure(string error) => new(false, default, error);

    override public string ToString() => IsSuccess ? $"Success: {Value}" : $"Failure: {Error}";
}
