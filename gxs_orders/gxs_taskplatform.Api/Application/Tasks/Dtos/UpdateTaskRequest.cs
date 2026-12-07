using System.ComponentModel.DataAnnotations;

namespace gxs_taskplatform.Api.Application.Tasks.Dtos;

public sealed record UpdateTaskRequest(
    [Required, MaxLength(512)] string Title,
    [Required, Url, MaxLength(2048)] string CallbackUrl,
    [MaxLength(100)] string? ListId = null,
    [MaxLength(16384)] string? Description = null,
    DateTime? DueDate = null);
