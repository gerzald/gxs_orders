using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using gxs_taskplatform.Api.Application.Common;
using gxs_taskplatform.Api.Application.Common.Integrations.TaskPlatform;
using gxs.core.Persistence;
using gxs.core.Results;
using gxs_taskplatform.Api.Application.Tasks.Dtos;
using gxs_taskplatform.Api.Application.Tasks.Processing;
using gxs_taskplatform.Api.Domain.Entities.Tasks;

namespace gxs_taskplatform.Api.Application.Tasks;

public class TaskService : ITaskService
{
    private const int MaxIdempotencyKeyLength = 200;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ITaskRequestRepository _requestRepository;
    private readonly ITaskPlatformClient _client;
    private readonly ITaskQueue _queue;
    private readonly IUnitOfWork _unitOfWork;

    public TaskService(ITaskRequestRepository requestRepository, ITaskPlatformClient client, ITaskQueue queue, IUnitOfWork unitOfWork)
    {
        _requestRepository = requestRepository;
        _client = client;
        _queue = queue;
        _unitOfWork = unitOfWork;
    }

    public Task<Result<TaskRequestResponse>> CreateAsync(string? idempotencyKey, CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        return AcceptAsync(
            idempotencyKey,
            TaskOperation.Create,
            null,
            request.CallbackUrl,
            JsonSerializer.Serialize(request, JsonOptions),
            cancellationToken);
    }

    public Task<Result<TaskRequestResponse>> UpdateAsync(string? idempotencyKey, string taskId, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        return AcceptAsync(
            idempotencyKey,
            TaskOperation.Update,
            taskId,
            request.CallbackUrl,
            JsonSerializer.Serialize(request, JsonOptions),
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
        TaskRequest? existing = await _requestRepository.GetByKeyAsync(idempotencyKey, cancellationToken);

        if (existing is null)
            return Result.NotFound($"No existe una petición con la clave '{idempotencyKey}'.");

        return Result.Ok(ToResponse(existing, false));
    }

    private async Task<Result<TaskRequestResponse>> AcceptAsync(
        string? idempotencyKey,
        TaskOperation operation,
        string? taskId,
        string callbackUrl,
        string requestBody,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return Result.ValidationError("El header Idempotency-Key es requerido.", "Idempotency-Key");

        if (idempotencyKey.Length > MaxIdempotencyKeyLength)
            return Result.ValidationError($"El header Idempotency-Key no puede exceder {MaxIdempotencyKeyLength} caracteres.", "Idempotency-Key");

        string requestHash = ComputeHash($"{operation}|{taskId}|{requestBody}");

        TaskRequest? existing = await _requestRepository.GetByKeyAsync(idempotencyKey, cancellationToken);

        if (existing is null)
        {
            existing = new TaskRequest
            {
                IdempotencyKey = idempotencyKey,
                Operation = operation,
                TaskId = taskId,
                CallbackUrl = callbackUrl,
                RequestBody = requestBody,
                RequestHash = requestHash,
                Status = TaskRequestStatus.Pending,
                CreatedBy = AuditUser.System
            };

            bool added = await _requestRepository.TryAddAsync(existing, cancellationToken);

            if (!added)
                return Result.Conflict("Ya existe una petición en curso con la misma clave de idempotencia.");

            await _queue.EnqueueAsync(idempotencyKey, cancellationToken);
            return Result.Ok(ToResponse(existing, false));
        }

        if (existing.RequestHash != requestHash)
            return Result.BusinessRuleViolation("La clave de idempotencia ya fue usada con una petición distinta.");

        if (existing.Status == TaskRequestStatus.Failed)
        {
            existing.Status = TaskRequestStatus.Pending;
            existing.Error = null;
            existing.UpdatedAt = DateTime.UtcNow;
            existing.UpdatedBy = AuditUser.System;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _queue.EnqueueAsync(idempotencyKey, cancellationToken);
            return Result.Ok(ToResponse(existing, false));
        }

        if (existing.Status == TaskRequestStatus.Completed && existing.NotifiedAt is null)
            await _queue.EnqueueAsync(idempotencyKey, cancellationToken);

        return Result.Ok(ToResponse(existing, true));
    }

    private static TaskRequestResponse ToResponse(TaskRequest request, bool replayed)
    {
        TaskResponse? response = request.ResponseBody is null
            ? null
            : JsonSerializer.Deserialize<TaskResponse>(request.ResponseBody, JsonOptions);

        return new TaskRequestResponse(
            request.IdempotencyKey,
            request.Operation,
            request.Status,
            request.ResponseStatusCode,
            response,
            request.Error,
            request.CreatedAt,
            request.UpdatedAt,
            request.NotifiedAt,
            replayed);
    }

    private static string ComputeHash(string value)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }
}
