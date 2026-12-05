using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.Dtos;

public record OrderSearchRequest(OrderStatus? Status, int? CustomerId, int Page, int Size);
