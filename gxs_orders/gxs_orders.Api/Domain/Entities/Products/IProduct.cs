namespace gxs_orders.Api.Domain.Entities.Products;

public interface IProduct
{
    int Id { get; set; }
    string Sku { get; set; }
    string Name { get; set; }
    decimal Price { get; set; }
}
