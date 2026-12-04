using gxs_orders.Api.Application.Products.Dtos;
using gxs_orders.Api.Domain.Entities.Products;

namespace gxs_orders.Api.Application.Products.Factories;

public class TShirtFactory : ProductFactory<TShirt, TShirtRequest>
{
    public override ProductType ProductType => ProductType.TShirt;

    protected override TShirt CreateProduct(TShirtRequest request) => new()
    {
        Size = request.Size.Trim(),
        Color = request.Color.Trim()
    };

    protected override void UpdateSpecific(TShirt product, TShirtRequest request)
    {
        product.Size = request.Size.Trim();
        product.Color = request.Color.Trim();
    }
}
