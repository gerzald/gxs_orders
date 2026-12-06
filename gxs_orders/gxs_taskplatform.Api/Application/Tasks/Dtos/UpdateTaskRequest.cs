using System.ComponentModel.DataAnnotations;

namespace gxs_taskplatform.Api.Application.Tasks.Dtos;

public sealed record UpdateTaskRequest(
    [property: Required, MaxLength(512)] string Title,
    [property: MaxLength(100)] string? ListId = null,
    [property: MaxLength(16384)] string? Description = null,
    DateTime? DueDate = null);
