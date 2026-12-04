namespace gxs_orders.Api.Application.Common.Results;

public interface IOperationResult
{
    ResultStatus Status { get; }
    IReadOnlyList<Error> Errors { get; }
    bool IsSuccess { get; }
}
