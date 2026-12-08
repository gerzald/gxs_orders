using System.ComponentModel.DataAnnotations;
using gxs_orders.Api.Application.Common.Paging;
using gxs_orders.Api.Application.Orders;
using gxs_orders.Api.Application.Orders.Dtos;
using gxs.core.Web;
using gxs_orders.Api.Domain.Entities.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gxs_orders.Api.Controllers.Orders;

[Authorize]
[ApiController]
[Route("api/ordenes")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<OrderResponse>>> Search(
        [FromQuery(Name = "estado")] OrderStatus? status,
        [FromQuery(Name = "cliente"), Range(1, int.MaxValue)] int? customerId,
        [FromQuery(Name = "page"), Range(1, int.MaxValue)] int page = 1,
        [FromQuery(Name = "size"), Range(1, 100)] int size = 10,
        CancellationToken cancellationToken = default)
    {
        OrderSearchRequest request = new(status, customerId, page, size);
        return this.ToActionResult(await _orders.SearchAsync(request, cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponse>> Get(int id, CancellationToken cancellationToken)
    {
        return this.ToActionResult(await _orders.GetAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(OrderRequest request, CancellationToken cancellationToken)
    {
        return this.ToActionResult(await _orders.CreateAsync(request, cancellationToken));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<OrderResponse>> Update(int id, OrderRequest request, CancellationToken cancellationToken)
    {
        return this.ToActionResult(await _orders.UpdateAsync(id, request, cancellationToken));
    }

    [HttpPost("{id:int}/estado")]
    public async Task<ActionResult<OrderResponse>> ChangeStatus(int id, ChangeOrderStatusRequest request, CancellationToken cancellationToken)
    {
        return this.ToActionResult(await _orders.ChangeStatusAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return this.ToActionResult(await _orders.DeleteAsync(id, cancellationToken));
    }
}
