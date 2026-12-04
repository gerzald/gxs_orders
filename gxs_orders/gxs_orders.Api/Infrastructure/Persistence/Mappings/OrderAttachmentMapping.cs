using gxs_orders.Api.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gxs_orders.Api.Infrastructure.Persistence.Mappings;

public class OrderAttachmentMapping : IEntityTypeConfiguration<OrderAttachment>
{
    public void Configure(EntityTypeBuilder<OrderAttachment> builder)
    {
        builder.ToTable("OrderAttachments");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Url).IsRequired().HasMaxLength(2048);
        builder.Property(a => a.Type).IsRequired().HasMaxLength(50);

        builder.HasOne(a => a.Order)
            .WithMany(o => o.OrderAttachments)
            .HasForeignKey(a => a.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(a => a.OrderId);
    }
}
