using System.ComponentModel.DataAnnotations;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders.Dtos;

public record ChangeOrderStatusRequest
{
    [Required, EnumDataType(typeof(OrderStatus))]
    public OrderStatus? Status { get; init; }
}
