using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.Dtos;

public record OrderResponse(
    int Id,
    int CustomerId,
    DateTime OrderDate,
    string? Description,
    OrderStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<OrderDetailResponse> Details)
{
    public static OrderResponse From(Order order)
    {
        List<OrderDetailResponse> details = order.OrderDetails
            .Select(d => new OrderDetailResponse(d.ProductId, d.Quantity, d.Price))
            .ToList();

        return new OrderResponse(
            order.Id,
            order.CustomerId,
            order.OrderDate,
            order.Description,
            order.Status,
            order.CreatedAt,
            order.UpdatedAt,
            details);
    }
}

public record OrderDetailResponse(int ProductId, int Quantity, decimal Price);
