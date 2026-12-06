namespace gxs.core.Results;

public class Result : IOperationResult
{
    public ResultStatus Status { get; }
    public IReadOnlyList<Error> Errors { get; }
    public bool IsSuccess => Status == ResultStatus.Ok;

    protected Result(ResultStatus status, IReadOnlyList<Error> errors)
    {
        Status = status;
        Errors = errors;
    }

    public static Result Ok() => new(ResultStatus.Ok, []);

    public static Result<T> Ok<T>(T value) => Result<T>.Success(value);

    public static Result ValidationError(string message, string? field = null)
        => new(ResultStatus.ValidationError, [new Error(message, field)]);

    public static Result ValidationError(IEnumerable<Error> errors)
        => new(ResultStatus.ValidationError, errors.ToList());

    public static Result NotFound(string message)
        => new(ResultStatus.NotFound, [new Error(message)]);

    public static Result BusinessRuleViolation(string message)
        => new(ResultStatus.BusinessRuleViolation, [new Error(message)]);

    public static Result Conflict(string message)
        => new(ResultStatus.Conflict, [new Error(message)]);

    public static Result ExternalError(string message)
        => new(ResultStatus.ExternalError, [new Error(message)]);
}
