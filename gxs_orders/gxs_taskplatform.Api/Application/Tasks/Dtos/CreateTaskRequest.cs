using System.ComponentModel.DataAnnotations;

namespace gxs_taskplatform.Api.Application.Tasks.Dtos;

public sealed record CreateTaskRequest(
    [Required, MaxLength(512)] string Title,
    [Required, MaxLength(100)] string ListId,
    [Required, Url, MaxLength(2048)] string CallbackUrl,
    [MaxLength(16384)] string? Description = null,
    DateTime? DueDate = null,
    [MaxLength(100)] IReadOnlyList<string>? ChecklistItems = null);
