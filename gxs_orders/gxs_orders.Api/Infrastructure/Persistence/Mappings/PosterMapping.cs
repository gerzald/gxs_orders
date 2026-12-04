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
    }
}
