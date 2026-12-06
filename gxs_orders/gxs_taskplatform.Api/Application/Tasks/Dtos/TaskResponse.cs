namespace gxs_taskplatform.Api.Application.Tasks.Dtos;

public sealed record TaskResponse(string TaskId, bool Replayed = false);
