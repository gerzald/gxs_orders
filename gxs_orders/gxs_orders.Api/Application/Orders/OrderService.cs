using FluentValidation;
using FluentValidation.Results;
using gxs_orders.Api.Application.Common;
using gxs.core.Persistence;
using gxs_orders.Api.Application.Common.Paging;
using gxs.core.Results;
using gxs_orders.Api.Application.Common.Validation;
using gxs_orders.Api.Application.Orders.Dtos;
using gxs_orders.Api.Application.Orders.States;
using gxs_orders.Api.Domain.Entities.Orders;

namespace gxs_orders.Api.Application.Orders;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<OrderRequest> _validator;
    private readonly IOrderStateResolver _stateResolver;

    public OrderService(
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IValidator<OrderRequest> validator,
        IOrderStateResolver stateResolver)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _validator = validator;
        _stateResolver = stateResolver;
    }

    public async Task<Result<PagedResponse<OrderResponse>>> SearchAsync(OrderSearchRequest request, CancellationToken cancellationToken = default)
    {
        (List<Order> orders, int totalCount) = await _orderRepository.SearchAsync(
            request.CustomerId, request.Status, request.Page, request.Size, cancellationToken);

        List<OrderResponse> items = orders.Select(OrderResponse.From).ToList();
        int totalPages = (int)Math.Ceiling(totalCount / (double)request.Size);

        return Result.Ok(new PagedResponse<OrderResponse>(items, request.Page, request.Size, totalCount, totalPages));
    }

    public async Task<Result<OrderResponse>> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        Order? order = await _orderRepository.GetByIdAsync(id, cancellationToken);
        if (order is null)
            return Result.NotFound($"No se encontró la orden con id '{id}'.");

        return Result.Ok(OrderResponse.From(order));
    }

    public async Task<Result<OrderResponse>> CreateAsync(OrderRequest request, CancellationToken cancellationToken = default)
    {
        ValidationResult validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result.ValidationError(validation.Errors.ToErrors());

        Order order = new()
        {
            CustomerId = request.CustomerId,
            OrderDate = DateTime.UtcNow,
            Description = request.Description,
            CreatedBy = AuditUser.System,
            OrderDetails = request.Details
                .Select(d => new OrderDetail
                {
                    ProductId = d.ProductId,
                    Quantity = d.Quantity,
                    Price = d.Price
                })
                .ToList()
        };

        _orderRepository.Add(order);
        await _stateResolver.Resolve(OrderStatus.Recibida).EnterAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok(OrderResponse.From(order));
    }

    public async Task<Result<OrderResponse>> UpdateAsync(int id, OrderRequest request, CancellationToken cancellationToken = default)
    {
        Order? order = await _orderRepository.GetByIdAsync(id, cancellationToken);
        if (order is null)
            return Result.NotFound($"No se encontró la orden con id '{id}'.");

        ValidationResult validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result.ValidationError(validation.Errors.ToErrors());

        order.CustomerId = request.CustomerId;
        order.Description = request.Description;
        order.UpdatedAt = DateTime.UtcNow;
        order.UpdatedBy = AuditUser.System;

        order.OrderDetails.RemoveAll(d => request.Details.All(r => r.ProductId != d.ProductId));

        foreach (OrderDetailRequest detailRequest in request.Details)
        {
            OrderDetail? existing = order.OrderDetails.FirstOrDefault(d => d.ProductId == detailRequest.ProductId);
            if (existing is null)
            {
                order.OrderDetails.Add(new OrderDetail
                {
                    ProductId = detailRequest.ProductId,
                    Quantity = detailRequest.Quantity,
                    Price = detailRequest.Price
                });
            }
            else
            {
                existing.Quantity = detailRequest.Quantity;
                existing.Price = detailRequest.Price;
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok(OrderResponse.From(order));
    }

    public async Task<Result<OrderResponse>> ChangeStatusAsync(int id, ChangeOrderStatusRequest request, CancellationToken cancellationToken = default)
    {
        Order? order = await _orderRepository.GetByIdAsync(id, cancellationToken);
        if (order is null)
            return Result.NotFound($"No se encontró la orden con id '{id}'.");

        IOrderState state = _stateResolver.Resolve(order.Status);
        Result transition = await state.TransitionToAsync(order, request.Status!.Value, cancellationToken);
        if (!transition.IsSuccess)
            return transition;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok(OrderResponse.From(order));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Order? order = await _orderRepository.GetByIdAsync(id, cancellationToken);
        if (order is null)
            return Result.NotFound($"No se encontró la orden con id '{id}'.");

        _orderRepository.Remove(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok();
    }
}
