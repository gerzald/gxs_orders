namespace gxs_orders.Api.Domain.Entities.Products;

public class Poster : Product
{
    public decimal HeightCm { get; set; }
    public decimal WidthCm { get; set; }
    public string Paper { get; set; } = string.Empty;
}
