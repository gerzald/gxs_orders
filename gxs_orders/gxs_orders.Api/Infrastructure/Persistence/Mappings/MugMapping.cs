using gxs_orders.Api.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gxs_orders.Api.Infrastructure.Persistence.Mappings;

public class MugMapping : IEntityTypeConfiguration<Mug>
{
    public void Configure(EntityTypeBuilder<Mug> builder)
    {
        builder.Property(m => m.Color).HasColumnName("Color").HasMaxLength(30);
    }
}
