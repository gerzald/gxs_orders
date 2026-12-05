namespace gxs_orders.Api.Application.Common.Paging;

public record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int Size, int TotalCount, int TotalPages);
