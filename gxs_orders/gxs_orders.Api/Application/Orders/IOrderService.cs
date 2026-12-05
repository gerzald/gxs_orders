using gxs_orders.Api.Application.Common.Paging;
using gxs_orders.Api.Application.Common.Results;
using gxs_orders.Api.Application.Orders.Dtos;

namespace gxs_orders.Api.Application.Orders;

public interface IOrderService
{
    Task<Result<PagedResponse<OrderResponse>>> SearchAsync(OrderSearchRequest request, CancellationToken cancellationToken = default);
    Task<Result<OrderResponse>> GetAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<OrderResponse>> CreateAsync(OrderRequest request, CancellationToken cancellationToken = default);
    Task<Result<OrderResponse>> UpdateAsync(int id, OrderRequest request, CancellationToken cancellationToken = default);
    Task<Result<OrderResponse>> ChangeStatusAsync(int id, ChangeOrderStatusRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
