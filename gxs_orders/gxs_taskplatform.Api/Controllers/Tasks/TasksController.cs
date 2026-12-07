using gxs.core.Results;
using gxs_taskplatform.Api.Application.Tasks;
using gxs_taskplatform.Api.Application.Tasks.Dtos;
using gxs.core.Web;
using Microsoft.AspNetCore.Mvc;

namespace gxs_taskplatform.Api.Controllers.Tasks;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private const string IdempotencyKeyHeader = "Idempotency-Key";
    private const string ReplayedHeader = "Idempotent-Replayed";

    private readonly ITaskService _tasks;

    public TasksController(ITaskService tasks)
    {
        _tasks = tasks;
    }

    [HttpPost]
    public async Task<ActionResult<TaskRequestResponse>> Create(
        [FromHeader(Name = IdempotencyKeyHeader)] string? idempotencyKey,
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        Result<TaskRequestResponse> result = await _tasks.CreateAsync(idempotencyKey, request, cancellationToken);
        AddReplayedHeader(result.Value);
        return this.ToAcceptedResult(result, $"api/tasks/requests/{idempotencyKey}");
    }

    [HttpPut("{taskId}")]
    public async Task<ActionResult<TaskRequestResponse>> Update(
        string taskId,
        [FromHeader(Name = IdempotencyKeyHeader)] string? idempotencyKey,
        UpdateTaskRequest request,
        CancellationToken cancellationToken)
    {
        Result<TaskRequestResponse> result = await _tasks.UpdateAsync(idempotencyKey, taskId, request, cancellationToken);
        AddReplayedHeader(result.Value);
        return this.ToAcceptedResult(result, $"api/tasks/requests/{idempotencyKey}");
    }

    [HttpGet("boards/{boardId}/lists")]
    public async Task<ActionResult<IReadOnlyList<TaskListResponse>>> GetLists(string boardId, CancellationToken cancellationToken)
    {
        return this.ToActionResult(await _tasks.GetListsAsync(boardId, cancellationToken));
    }

    [HttpGet("requests/{idempotencyKey}")]
    public async Task<ActionResult<TaskRequestResponse>> GetRequest(string idempotencyKey, CancellationToken cancellationToken)
    {
        return this.ToActionResult(await _tasks.GetRequestAsync(idempotencyKey, cancellationToken));
    }

    private void AddReplayedHeader(TaskRequestResponse? response)
    {
        if (response is { Replayed: true })
            Response.Headers[ReplayedHeader] = "true";
    }
}
