using gxs_orders.Api.Application.Products.Dtos;
using gxs_orders.Api.Domain.Entities.Products;

namespace gxs_orders.Api.Application.Products.Factories;

public class PosterFactory : ProductFactory<Poster, PosterRequest>
{
    public override ProductType ProductType => ProductType.Poster;

    protected override Poster CreateProduct(PosterRequest request) => new()
    {
        HeightCm = request.HeightCm,
        WidthCm = request.WidthCm,
        Paper = request.Paper.Trim()
    };

    protected override void UpdateSpecific(Poster product, PosterRequest request)
    {
        product.HeightCm = request.HeightCm;
        product.WidthCm = request.WidthCm;
        product.Paper = request.Paper.Trim();
    }
}
