using gxs_orders.Api.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gxs_orders.Api.Infrastructure.Persistence.Mappings;

public class TShirtMapping : IEntityTypeConfiguration<TShirt>
{
    public void Configure(EntityTypeBuilder<TShirt> builder)
    {
        builder.Property(t => t.Size).HasMaxLength(10);
        builder.Property(t => t.Color).HasColumnName("Color").HasMaxLength(30);

        DateTime seedDate = new DateTime(2026, 12, 5);
        builder.HasData(
            new TShirt { Id = 1, Sku = "TSH-001", Name = "Camiseta Clásica", Price = 19.99m, Size = "M", Color = "Blanco", CreatedAt = seedDate, CreatedBy = "system" },
            new TShirt { Id = 2, Sku = "TSH-002", Name = "Camiseta Premium", Price = 29.99m, Size = "L", Color = "Negro", CreatedAt = seedDate, CreatedBy = "system" });
    }
}
