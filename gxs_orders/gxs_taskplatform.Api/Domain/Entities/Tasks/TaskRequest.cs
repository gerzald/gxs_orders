using gxs_taskplatform.Api.Domain.Common;

namespace gxs_taskplatform.Api.Domain.Entities.Tasks;

public class TaskRequest : BaseEntity
{
    public string IdempotencyKey { get; set; } = string.Empty;
    public TaskOperation Operation { get; set; }
    public string? TaskId { get; set; }
    public string CallbackUrl { get; set; } = string.Empty;
    public string RequestBody { get; set; } = string.Empty;
    public string RequestHash { get; set; } = string.Empty;
    public TaskRequestStatus Status { get; set; }
    public int? ResponseStatusCode { get; set; }
    public string? ResponseBody { get; set; }
    public string? Error { get; set; }
    public DateTime? NotifiedAt { get; set; }
}
