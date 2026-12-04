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
    }
}
