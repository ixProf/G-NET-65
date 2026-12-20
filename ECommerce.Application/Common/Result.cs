namespace ECommerce.Application.Common;

public class Result
{
    protected Result(bool isSuccess, IReadOnlyList<Error> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public IReadOnlyList<Error> Errors { get; }

    public static Result Ok()
        => new(true, Array.Empty<Error>());

    public static Result Fail(Error error)
        => new(false, new[] { error });

    public static Result Fail(IReadOnlyList<Error> errors)
        => new(false, errors);
}

public class Result<TValue> : Result
{
    public TValue Data { get; set; }

    public Result(TValue value) : base(true, Array.Empty<Error>())
    {
        Data = value;
    }

    public Result(Error error) : base(false, new[] { error })
    {
        Data = default!;
    }

    public Result(IReadOnlyList<Error> errors) : base(false, errors)
    {
        Data = default!;
    }

    public static Result<TValue> Ok(TValue value) => new Result<TValue>(value);

    public new static Result<TValue> Fail(Error error) => new Result<TValue>(error);

    public new static Result<TValue> Fail(IReadOnlyList<Error> errors) => new Result<TValue>(errors);
    
    
    
    public static implicit operator Result<TValue>(TValue value)
        => Ok(value);
    public static implicit operator Result<TValue>(Error error)
        => Fail(error);
    
}