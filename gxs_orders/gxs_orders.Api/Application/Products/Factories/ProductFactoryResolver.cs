using gxs_orders.Api.Application.Products.Dtos;
using gxs_orders.Api.Domain.Common;

namespace gxs_orders.Api.Application.Products.Factories;

public class ProductFactoryResolver : IProductFactoryResolver
{
    private readonly IEnumerable<IProductFactory> _factories;

    public ProductFactoryResolver(IEnumerable<IProductFactory> factories)
    {
        _factories = factories;
    }

    public IProductFactory Resolve(ProductRequest request)
        => _factories.FirstOrDefault(f => f.ProductType == request.ProductType)
           ?? throw new DomainException("Tipo de producto no soportado.");
}
