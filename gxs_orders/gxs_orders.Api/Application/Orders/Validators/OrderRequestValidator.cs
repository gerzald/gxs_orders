using FluentValidation;
using gxs_orders.Api.Application.Customers;
using gxs_orders.Api.Application.Orders.Dtos;
using gxs_orders.Api.Application.Products;
using gxs_orders.Api.Domain.Entities.Products;

namespace gxs_orders.Api.Application.Orders.Validators;

public class OrderRequestValidator : AbstractValidator<OrderRequest>
{
    public OrderRequestValidator(ICustomerRepository customerRepository, IProductRepository productRepository)
    {
        RuleFor(x => x.CustomerId)
            .MustAsync(async (customerId, ct) => await customerRepository.ExistsAsync(customerId, ct))
            .WithMessage("El cliente no existe.");

        RuleFor(x => x.Details)
            .Must(details => details.Select(d => d.ProductId).Distinct().Count() == details.Count)
            .WithMessage("No se puede repetir un producto en los detalles.");

        RuleFor(x => x.Details)
            .MustAsync(async (details, ct) =>
            {
                List<int> productIds = details.Select(d => d.ProductId).Distinct().ToList();
                IReadOnlyList<Product> found = await productRepository.ListByIdsAsync(productIds, ct);
                return found.Count == productIds.Count;
            })
            .WithMessage("Uno o más productos no existen.");
    }
}
