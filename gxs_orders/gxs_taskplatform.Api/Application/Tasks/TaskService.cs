using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using gxs_taskplatform.Api.Application.Common;
using gxs_taskplatform.Api.Application.Common.Integrations.TaskPlatform;
using gxs.core.Persistence;
using gxs.core.Results;
using gxs_taskplatform.Api.Application.Tasks.Dtos;
using gxs_taskplatform.Api.Domain.Entities.Tasks;

namespace gxs_taskplatform.Api.Application.Tasks;

public class TaskService : ITaskService
{
    private const int MaxIdempotencyKeyLength = 200;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ITaskRequestRepository _requests;
    private readonly ITaskPlatformClient _client;
    private readonly IUnitOfWork _unitOfWork;

    public TaskService(ITaskRequestRepository requests, ITaskPlatformClient client, IUnitOfWork unitOfWork)
    {
        _requests = requests;
        _client = client;
        _unitOfWork = unitOfWork;
    }

    public Task<Result<TaskResponse>> CreateAsync(string? idempotencyKey, CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        TaskPlatformRequest platformRequest = new(request.Title, request.ListId, request.Description, request.DueDate);

        return ExecuteAsync(
            idempotencyKey,
            TaskOperation.Create,
            null,
            JsonSerializer.Serialize(request, JsonOptions),
            ct => _client.CreateTaskAsync(platformRequest, ct),
            StatusCodes.Status201Created,
            cancellationToken);
    }

    public Task<Result<TaskResponse>> UpdateAsync(string? idempotencyKey, string taskId, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        TaskPlatformRequest platformRequest = new(request.Title, request.ListId, request.Description, request.DueDate);

        return ExecuteAsync(
            idempotencyKey,
            TaskOperation.Update,
            taskId,
            JsonSerializer.Serialize(request, JsonOptions),
            ct => _client.UpdateTaskAsync(taskId, platformRequest, ct),
            StatusCodes.Status200OK,
            cancellationToken);
    }

    public async Task<Result<IReadOnlyList<TaskListResponse>>> GetListsAsync(string boardId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(boardId))
            return Result.ValidationError("El Id del tablero es requerido.", "boardId");

        try
        {
            IReadOnlyList<TaskPlatformList> lists = await _client.GetListsAsync(boardId, cancellationToken);

            IReadOnlyList<TaskListResponse> response = lists
                .Select(list => new TaskListResponse(list.Id, list.Name, list.Closed))
                .ToList();

            return Result.Ok(response);
        }
        catch (TaskPlatformException ex)
        {
            return Result.ExternalError(ex.Message);
        }
    }

    public async Task<Result<TaskRequestResponse>> GetRequestAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        TaskRequest? existing = await _requests.GetByKeyAsync(idempotencyKey, cancellationToken);

        if (existing is null)
            return Result.NotFound($"No existe una petición con la clave '{idempotencyKey}'.");

        TaskResponse? response = existing.ResponseBody is null
            ? null
            : JsonSerializer.Deserialize<TaskResponse>(existing.ResponseBody, JsonOptions);

        return Result.Ok(new TaskRequestResponse(
            existing.IdempotencyKey,
            existing.Operation,
            existing.Status,
            existing.ResponseStatusCode,
            response,
            existing.Error,
            existing.CreatedAt,
            existing.UpdatedAt));
    }

    private async Task<Result<TaskResponse>> ExecuteAsync(
        string? idempotencyKey,
        TaskOperation operation,
        string? taskId,
        string requestBody,
        Func<CancellationToken, Task<string>> callPlatform,
        int successStatusCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return Result.ValidationError("El header Idempotency-Key es requerido.", "Idempotency-Key");

        if (idempotencyKey.Length > MaxIdempotencyKeyLength)
            return Result.ValidationError($"El header Idempotency-Key no puede exceder {MaxIdempotencyKeyLength} caracteres.", "Idempotency-Key");

        string requestHash = ComputeHash($"{operation}|{taskId}|{requestBody}");

        TaskRequest? existing = await _requests.GetByKeyAsync(idempotencyKey, cancellationToken);

        if (existing is null)
        {
            existing = new TaskRequest
            {
                IdempotencyKey = idempotencyKey,
                Operation = operation,
                TaskId = taskId,
                RequestBody = requestBody,
                RequestHash = requestHash,
                Status = TaskRequestStatus.Pending,
                CreatedBy = AuditUser.System
            };

            bool added = await _requests.TryAddAsync(existing, cancellationToken);

            if (!added)
                return Result.Conflict("Ya existe una petición en curso con la misma clave de idempotencia.");
        }
        else
        {
            if (existing.RequestHash != requestHash)
                return Result.BusinessRuleViolation("La clave de idempotencia ya fue usada con una petición distinta.");

            if (existing.Status == TaskRequestStatus.Completed && existing.ResponseBody is not null)
            {
                TaskResponse stored = JsonSerializer.Deserialize<TaskResponse>(existing.ResponseBody, JsonOptions)!;
                return Result.Ok(stored with { Replayed = true });
            }

            if (existing.Status == TaskRequestStatus.Pending)
                return Result.Conflict("La petición original con esta clave de idempotencia sigue en curso.");

            existing.Status = TaskRequestStatus.Pending;
            existing.Error = null;
            existing.UpdatedAt = DateTime.UtcNow;
            existing.UpdatedBy = AuditUser.System;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        try
        {
            string externalTaskId = await callPlatform(cancellationToken);

            existing.Status = TaskRequestStatus.Completed;
            existing.ResponseStatusCode = successStatusCode;
            existing.ResponseBody = JsonSerializer.Serialize(new TaskResponse(externalTaskId), JsonOptions);
            existing.Error = null;
            existing.UpdatedAt = DateTime.UtcNow;
            existing.UpdatedBy = AuditUser.System;
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);

            return Result.Ok(new TaskResponse(externalTaskId));
        }
        catch (TaskPlatformException ex)
        {
            await MarkFailedAsync(existing, ex.Message);
            return Result.ExternalError(ex.Message);
        }
        catch (OperationCanceledException)
        {
            await MarkFailedAsync(existing, "La petición fue cancelada.");
            throw;
        }
    }

    private async Task MarkFailedAsync(TaskRequest taskRequest, string error)
    {
        taskRequest.Status = TaskRequestStatus.Failed;
        taskRequest.Error = error;
        taskRequest.UpdatedAt = DateTime.UtcNow;
        taskRequest.UpdatedBy = AuditUser.System;
        await _unitOfWork.SaveChangesAsync(CancellationToken.None);
    }

    private static string ComputeHash(string value)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }
}
