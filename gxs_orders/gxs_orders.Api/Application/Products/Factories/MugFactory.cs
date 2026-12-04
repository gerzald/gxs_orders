using gxs_orders.Api.Application.Products.Dtos;
using gxs_orders.Api.Domain.Entities.Products;

namespace gxs_orders.Api.Application.Products.Factories;

public class MugFactory : ProductFactory<Mug, MugRequest>
{
    public override ProductType ProductType => ProductType.Mug;

    protected override Mug CreateProduct(MugRequest request) => new()
    {
        CapacityMl = request.CapacityMl,
        Color = request.Color.Trim()
    };

    protected override void UpdateSpecific(Mug product, MugRequest request)
    {
        product.CapacityMl = request.CapacityMl;
        product.Color = request.Color.Trim();
    }
}
