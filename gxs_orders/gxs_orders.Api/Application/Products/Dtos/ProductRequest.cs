using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using gxs_orders.Api.Domain.Entities.Products;

namespace gxs_orders.Api.Application.Products.Dtos;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "productType")]
[JsonDerivedType(typeof(TShirtRequest), "TShirt")]
[JsonDerivedType(typeof(MugRequest), "Mug")]
[JsonDerivedType(typeof(PosterRequest), "Poster")]
public abstract record ProductRequest
{
    [JsonIgnore]
    public abstract ProductType ProductType { get; }

    [Required, StringLength(50)]
    public string Sku { get; init; } = string.Empty;

    [Required, StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999999999.99")]
    public decimal Price { get; init; }
}

public sealed record TShirtRequest : ProductRequest
{
    [JsonIgnore]
    public override ProductType ProductType => ProductType.TShirt;

    [Required, StringLength(10)]
    public string Size { get; init; } = string.Empty;

    [Required, StringLength(30)]
    public string Color { get; init; } = string.Empty;
}

public sealed record MugRequest : ProductRequest
{
    [JsonIgnore]
    public override ProductType ProductType => ProductType.Mug;

    [Range(1, 5000)]
    public int CapacityMl { get; init; }

    [Required, StringLength(30)]
    public string Color { get; init; } = string.Empty;
}

public sealed record PosterRequest : ProductRequest
{
    [JsonIgnore]
    public override ProductType ProductType => ProductType.Poster;

    [Range(typeof(decimal), "1", "9999.99")]
    public decimal HeightCm { get; init; }

    [Range(typeof(decimal), "1", "9999.99")]
    public decimal WidthCm { get; init; }

    [Required, StringLength(50)]
    public string Paper { get; init; } = string.Empty;
}
