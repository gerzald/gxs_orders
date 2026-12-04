using gxs_orders.Api.Application.Products.Dtos;
using gxs_orders.Api.Domain.Entities.Products;

namespace gxs_orders.Api.Application.Products.Factories;

public abstract class ProductFactory<TProduct, TRequest> : IProductFactory
    where TProduct : Product
    where TRequest : ProductRequest
{
    public abstract ProductType ProductType { get; }

    public bool Supports(Product product) => product is TProduct;

    public Product Create(ProductRequest request)
    {
        TRequest typedRequest = (TRequest)request;
        TProduct product = CreateProduct(typedRequest);
        ApplyCommon(product, typedRequest);
        return product;
    }

    public void Update(Product product, ProductRequest request)
    {
        TProduct typedProduct = (TProduct)product;
        TRequest typedRequest = (TRequest)request;
        ApplyCommon(typedProduct, typedRequest);
        UpdateSpecific(typedProduct, typedRequest);
    }

    protected abstract TProduct CreateProduct(TRequest request);

    protected abstract void UpdateSpecific(TProduct product, TRequest request);

    private static void ApplyCommon(Product product, ProductRequest request)
    {
        product.Sku = request.Sku.Trim().ToUpperInvariant();
        product.Name = request.Name.Trim();
        product.Price = request.Price;
    }
}
