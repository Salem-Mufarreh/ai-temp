namespace foras_core_common;

public class Result
{
    private readonly List<Error> _errors;

    public IReadOnlyList<Error> Errors => _errors;

    protected Result(IEnumerable<Error>? errors = null)
    {
        errors ??= [];
        _errors = errors.ToList();
    }

    public bool IsSuccess => _errors.Count == 0;
    public bool IsFailure => !IsSuccess;

    public static Result Success() => new();

    public static Result Fail(Error error) => new([error]);

    public static Result Fail(IEnumerable<Error> errors)
    {
        return new Result(errors);
    }
}

public class Result<T> : Result
{
    private readonly T? _value;

    private Result(T value)
    {
        _value = value;
    }
    public bool HasValue => IsSuccess && _value is not null;

    public T Value => IsFailure
        ? throw new InvalidOperationException("The value of a failure result can't be accessed.")
        : _value!;

    private Result(IEnumerable<Error> errors) : base(errors)
    {
        _value = default;
    }

    public static Result<T> Success(T value)
    {
        return new Result<T>(value);
    }

    public new static Result<T> Fail(Error error)
    {
        return new Result<T>([error]);
    }

    public new static Result<T> Fail(IEnumerable<Error> errors)
    {
        return new Result<T>(errors);
    }

    public Result<U> Map<U>(Func<T, U> map)
    {
        return IsSuccess ? Result<U>.Success(map(Value)) : Result<U>.Fail(Errors);
    }

    public static implicit operator Result<T>(T value) => Success(value);

    public static implicit operator Result<T>(Error error) => Fail(error);
}