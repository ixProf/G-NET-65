using System.Diagnostics.CodeAnalysis;

namespace GymManagement.BLL.Services;

public class Result
{
    public bool IsSuccess => Error is null;

    [MemberNotNullWhen(true, nameof(Error))]
    public bool IsFailure => !IsSuccess;

    public string? Error { get; }
    public bool IsNotFound { get; }

    private protected Result() { }

    private protected Result(string error, bool isNotFound)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(error);
        Error = error;
        IsNotFound = isNotFound;
    }

    public static Result Success() => new();
    public static Result Failure(string error) => new(error, false);
    public static Result NotFound(string error) => new(error, true);
}

public sealed class Result<T> : Result where T : notnull
{
    private readonly T? _value;

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("A failed result has no value.");

    private Result(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _value = value;
    }

    private Result(string error, bool isNotFound) : base(error, isNotFound) { }

    public static Result<T> Success(T value) => new(value);
    public new static Result<T> Failure(string error) => new(error, false);
    public new static Result<T> NotFound(string error) => new(error, true);
}
