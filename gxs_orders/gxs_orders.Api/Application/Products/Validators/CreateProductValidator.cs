using FluentValidation;
using gxs_orders.Api.Application.Products.Dtos;

namespace gxs_orders.Api.Application.Products.Validators;

public class CreateProductValidator : AbstractValidator<ProductRequest>
{
    public CreateProductValidator(IProductRepository productRepository)
    {
        RuleFor(x => x.Sku)
            .MustAsync(async (sku, ct) => !await productRepository.SkuExistsAsync(sku, null, ct))
            .WithMessage("Ya existe un producto con este SKU.");
    }
}
