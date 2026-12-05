using System.ComponentModel.DataAnnotations;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.Dtos;

public record OrderRequest
{
    [Range(1, int.MaxValue)]
    public int CustomerId { get; init; }

    [StringLength(2000)]
    public string? Description { get; init; }

    [EnumDataType(typeof(OrderStatus))]
    public OrderStatus Status { get; init; } = OrderStatus.Recibida;

    [Required, MinLength(1)]
    public List<OrderDetailRequest> Details { get; init; } = new();
}

public record OrderDetailRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Range(1, 10000)]
    public int Quantity { get; init; }

    [Range(typeof(decimal), "0.01", "999999999999999.99")]
    public decimal Price { get; init; }
}
