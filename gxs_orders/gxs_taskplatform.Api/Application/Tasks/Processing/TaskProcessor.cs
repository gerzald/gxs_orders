using System.Text.Json;
using gxs.core.Persistence;
using gxs.core.Webhooks;
using gxs_taskplatform.Api.Application.Common;
using gxs_taskplatform.Api.Application.Common.Integrations.TaskPlatform;
using gxs_taskplatform.Api.Application.Common.Integrations.Webhooks;
using gxs_taskplatform.Api.Application.Tasks.Dtos;
using gxs_taskplatform.Api.Domain.Entities.Tasks;

namespace gxs_taskplatform.Api.Application.Tasks.Processing;

public class TaskProcessor : ITaskProcessor
{
    private const string ChecklistName = "Productos";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ITaskRequestRepository _requestRepository;
    private readonly ITaskPlatformClient _client;
    private readonly IWebhookNotifier _notifier;
    private readonly IUnitOfWork _unitOfWork;

    public TaskProcessor(
        ITaskRequestRepository requestRepository,
        ITaskPlatformClient client,
        IWebhookNotifier notifier,
        IUnitOfWork unitOfWork)
    {
        _requestRepository = requestRepository;
        _client = client;
        _notifier = notifier;
        _unitOfWork = unitOfWork;
    }

    public async Task ProcessAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        TaskRequest? request = await _requestRepository.GetByKeyAsync(idempotencyKey, cancellationToken);
        if (request is null)
            return;

        if (request.Status == TaskRequestStatus.Pending)
            await CallPlatformAsync(request, cancellationToken);

        if (request.Status == TaskRequestStatus.Pending || request.NotifiedAt is not null)
            return;

        await NotifyAsync(request, cancellationToken);
    }

    private async Task CallPlatformAsync(TaskRequest request, CancellationToken cancellationToken)
    {
        try
        {
            string taskId = await SendToPlatformAsync(request, cancellationToken);

            request.Status = TaskRequestStatus.Completed;
            request.TaskId = taskId;
            request.ResponseStatusCode = request.Operation == TaskOperation.Create
                ? StatusCodes.Status201Created
                : StatusCodes.Status200OK;
            request.ResponseBody = JsonSerializer.Serialize(new TaskResponse(taskId), JsonOptions);
            request.Error = null;
            Touch(request);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
        catch (TaskPlatformException ex)
        {
            await MarkFailedAsync(request, ex.Message);
        }
        catch (ArgumentException ex)
        {
            await MarkFailedAsync(request, ex.Message);
        }
        catch (OperationCanceledException)
        {
            await MarkFailedAsync(request, "La petición fue cancelada.");
            throw;
        }
    }

    private async Task<string> SendToPlatformAsync(TaskRequest request, CancellationToken cancellationToken)
    {
        if (request.Operation == TaskOperation.Create)
        {
            CreateTaskRequest create = JsonSerializer.Deserialize<CreateTaskRequest>(request.RequestBody, JsonOptions)!;
            string taskId = request.TaskId ?? await CreateCardAsync(request, create, cancellationToken);

            if (create.ChecklistItems is { Count: > 0 })
                await _client.AddChecklistAsync(taskId, ChecklistName, create.ChecklistItems, cancellationToken);

            return taskId;
        }

        UpdateTaskRequest update = JsonSerializer.Deserialize<UpdateTaskRequest>(request.RequestBody, JsonOptions)!;
        TaskPlatformRequest updateRequest = new(update.Title, update.ListId, update.Description, update.DueDate);
        return await _client.UpdateTaskAsync(request.TaskId!, updateRequest, cancellationToken);
    }

    private async Task<string> CreateCardAsync(TaskRequest request, CreateTaskRequest create, CancellationToken cancellationToken)
    {
        TaskPlatformRequest createRequest = new(create.Title, create.ListId, create.Description, create.DueDate);
        string taskId = await _client.CreateTaskAsync(createRequest, cancellationToken);

        // Se persiste el id antes del checklist para que un reintento no duplique la tarjeta.
        request.TaskId = taskId;
        Touch(request);
        await _unitOfWork.SaveChangesAsync(CancellationToken.None);

        return taskId;
    }

    private async Task NotifyAsync(TaskRequest request, CancellationToken cancellationToken)
    {
        TaskNotificationOperation operation = request.Operation == TaskOperation.Create
            ? TaskNotificationOperation.Create
            : TaskNotificationOperation.Update;

        TaskNotificationStatus status = request.Status == TaskRequestStatus.Completed
            ? TaskNotificationStatus.Completed
            : TaskNotificationStatus.Failed;

        TaskPlatformNotification notification = new(
            request.IdempotencyKey,
            operation,
            status,
            request.TaskId,
            request.Error,
            DateTime.UtcNow);

        bool delivered = await _notifier.NotifyAsync(request.CallbackUrl, notification, cancellationToken);
        if (!delivered)
            return;

        request.NotifiedAt = DateTime.UtcNow;
        Touch(request);
        await _unitOfWork.SaveChangesAsync(CancellationToken.None);
    }

    private async Task MarkFailedAsync(TaskRequest request, string error)
    {
        request.Status = TaskRequestStatus.Failed;
        request.Error = error;
        Touch(request);
        await _unitOfWork.SaveChangesAsync(CancellationToken.None);
    }

    private static void Touch(TaskRequest request)
    {
        request.UpdatedAt = DateTime.UtcNow;
        request.UpdatedBy = AuditUser.System;
    }
}
