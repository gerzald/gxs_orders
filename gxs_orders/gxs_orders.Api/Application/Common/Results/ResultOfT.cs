namespace gxs_orders.Api.Application.Common.Results;

public sealed class Result<T> : IOperationResult
{
    public T? Value { get; }
    public ResultStatus Status { get; }
    public IReadOnlyList<Error> Errors { get; }
    public bool IsSuccess => Status == ResultStatus.Ok;

    private Result(T? value, ResultStatus status, IReadOnlyList<Error> errors)
    {
        Value = value;
        Status = status;
        Errors = errors;
    }

    internal static Result<T> Success(T value) => new(value, ResultStatus.Ok, []);

    public static implicit operator Result<T>(Result failure)
    {
        if (failure.IsSuccess)
            throw new InvalidOperationException("Un Result exitoso sin valor no se puede convertir a Result<T>. Use Result.Ok(value).");

        return new Result<T>(default, failure.Status, failure.Errors);
    }
}
