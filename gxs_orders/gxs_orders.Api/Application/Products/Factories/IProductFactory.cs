using gxs_orders.Api.Application.Products.Dtos;
using gxs_orders.Api.Domain.Entities.Products;

namespace gxs_orders.Api.Application.Products.Factories;

public interface IProductFactory
{
    ProductType ProductType { get; }
    bool Supports(Product product);
    Product Create(ProductRequest request);
    void Update(Product product, ProductRequest request);
}
