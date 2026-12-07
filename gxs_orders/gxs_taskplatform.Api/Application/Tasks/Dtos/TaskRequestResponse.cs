using gxs_taskplatform.Api.Domain.Entities.Tasks;

namespace gxs_taskplatform.Api.Application.Tasks.Dtos;

public sealed record TaskRequestResponse(
    string IdempotencyKey,
    TaskOperation Operation,
    TaskRequestStatus Status,
    int? ResponseStatusCode,
    TaskResponse? Response,
    string? Error,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? NotifiedAt = null,
    bool Replayed = false);
