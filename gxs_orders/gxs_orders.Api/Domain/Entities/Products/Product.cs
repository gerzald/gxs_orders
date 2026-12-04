using gxs_orders.Api.Domain.Common;

namespace gxs_orders.Api.Domain.Entities.Products;

public abstract class Product : BaseEntity, IProduct
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
