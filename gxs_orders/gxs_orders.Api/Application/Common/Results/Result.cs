using FluentValidation.Results;

namespace gxs_orders.Api.Application.Common.Results;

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

    public static Result ValidationError(IEnumerable<ValidationFailure> failures)
        => new(ResultStatus.ValidationError,
            failures.Select(f => new Error(f.ErrorMessage, f.PropertyName)).ToList());

    public static Result NotFound(string message)
        => new(ResultStatus.NotFound, [new Error(message)]);

    public static Result BusinessRuleViolation(string message)
        => new(ResultStatus.BusinessRuleViolation, [new Error(message)]);
}
