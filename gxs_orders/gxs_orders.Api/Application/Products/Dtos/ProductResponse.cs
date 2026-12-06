using System.Text.Json.Serialization;
using gxs_orders.Api.Domain.Common;
using gxs_orders.Api.Domain.Entities.Products;

namespace gxs_orders.Api.Application.Products.Dtos;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "productType")]
[JsonDerivedType(typeof(TShirtResponse), "TShirt")]
[JsonDerivedType(typeof(MugResponse), "Mug")]
[JsonDerivedType(typeof(PosterResponse), "Poster")]
public abstract record ProductResponse(int Id, string Sku, string Name, decimal Price, DateTime CreatedAt)
{
    [JsonIgnore]
    public abstract ProductType ProductType { get; }

    public static ProductResponse From(Product product) => product switch
    {
        TShirt t => new TShirtResponse(t.Id, t.Sku, t.Name, t.Price, t.CreatedAt, t.Size, t.Color),
        Mug m => new MugResponse(m.Id, m.Sku, m.Name, m.Price, m.CreatedAt, m.CapacityMl, m.Color),
        Poster p => new PosterResponse(p.Id, p.Sku, p.Name, p.Price, p.CreatedAt, p.HeightCm, p.WidthCm, p.Paper),
        _ => throw new DomainException($"Tipo de producto no soportado '{product.GetType().Name}'.")
    };
}

public sealed record TShirtResponse(int Id, string Sku, string Name, decimal Price, DateTime CreatedAt, string Size, string Color)
    : ProductResponse(Id, Sku, Name, Price, CreatedAt)
{
    [JsonIgnore]
    public override ProductType ProductType => ProductType.TShirt;
}

public sealed record MugResponse(int Id, string Sku, string Name, decimal Price, DateTime CreatedAt, int CapacityMl, string Color)
    : ProductResponse(Id, Sku, Name, Price, CreatedAt)
{
    [JsonIgnore]
    public override ProductType ProductType => ProductType.Mug;
}

public sealed record PosterResponse(int Id, string Sku, string Name, decimal Price, DateTime CreatedAt, decimal HeightCm, decimal WidthCm, string Paper)
    : ProductResponse(Id, Sku, Name, Price, CreatedAt)
{
    [JsonIgnore]
    public override ProductType ProductType => ProductType.Poster;
}
