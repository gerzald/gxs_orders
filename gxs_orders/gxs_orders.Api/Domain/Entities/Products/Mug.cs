namespace gxs_orders.Api.Domain.Entities.Products;

public class Mug : Product
{
    public int CapacityMl { get; set; }
    public string Color { get; set; } = string.Empty;
}
