using gxs_orders.Api.Application.Products.Dtos;

namespace gxs_orders.Api.Application.Products.Factories;

public interface IProductFactoryResolver
{
    IProductFactory Resolve(ProductRequest request);
}
