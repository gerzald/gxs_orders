using gxs_orders.Api.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gxs_orders.Api.Infrastructure.Persistence.Mappings;

public class PosterMapping : IEntityTypeConfiguration<Poster>
{
    public void Configure(EntityTypeBuilder<Poster> builder)
    {
        builder.Property(p => p.HeightCm).HasColumnType("decimal(6,2)");
        builder.Property(p => p.WidthCm).HasColumnType("decimal(6,2)");
        builder.Property(p => p.Paper).HasMaxLength(50);

        DateTime seedDate = new DateTime(2026, 12, 5);
        builder.HasData(
            new Poster { Id = 5, Sku = "POS-001", Name = "Póster A3", Price = 14.99m, HeightCm = 42.0m, WidthCm = 29.7m, Paper = "Mate", CreatedAt = seedDate, CreatedBy = "system" },
            new Poster { Id = 6, Sku = "POS-002", Name = "Póster A2", Price = 24.99m, HeightCm = 59.4m, WidthCm = 42.0m, Paper = "Brillante", CreatedAt = seedDate, CreatedBy = "system" });
    }
}
