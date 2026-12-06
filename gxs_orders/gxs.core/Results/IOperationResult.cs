namespace gxs.core.Results;

public interface IOperationResult
{
    ResultStatus Status { get; }
    IReadOnlyList<Error> Errors { get; }
    bool IsSuccess { get; }
}
