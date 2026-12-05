using gxs_orders.Api.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gxs_orders.Api.Infrastructure.Persistence.Mappings;

public class MugMapping : IEntityTypeConfiguration<Mug>
{
    public void Configure(EntityTypeBuilder<Mug> builder)
    {
        builder.Property(m => m.Color).HasColumnName("Color").HasMaxLength(30);

        DateTime seedDate = new DateTime(2026, 12, 5);
        builder.HasData(
            new Mug { Id = 3, Sku = "MUG-001", Name = "Taza Estándar", Price = 9.99m, CapacityMl = 330, Color = "Blanco", CreatedAt = seedDate, CreatedBy = "system" },
            new Mug { Id = 4, Sku = "MUG-002", Name = "Taza Grande", Price = 12.99m, CapacityMl = 450, Color = "Negro", CreatedAt = seedDate, CreatedBy = "system" });
    }
}
