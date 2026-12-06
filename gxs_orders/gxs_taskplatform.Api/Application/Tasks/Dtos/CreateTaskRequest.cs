using System.ComponentModel.DataAnnotations;

namespace gxs_taskplatform.Api.Application.Tasks.Dtos;

public sealed record CreateTaskRequest(
    [property: Required, MaxLength(512)] string Title,
    [property: Required, MaxLength(100)] string ListId,
    [property: MaxLength(16384)] string? Description = null,
    DateTime? DueDate = null);
