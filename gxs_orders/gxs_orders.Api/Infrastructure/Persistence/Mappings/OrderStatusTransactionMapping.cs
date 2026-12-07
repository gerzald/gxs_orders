using gxs_orders.Api.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gxs_orders.Api.Infrastructure.Persistence.Mappings;

public class OrderStatusTransactionMapping : IEntityTypeConfiguration<OrderStatusTransaction>
{
    public void Configure(EntityTypeBuilder<OrderStatusTransaction> builder)
    {
        builder.ToTable("OrderStatusTransactions");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.IdempotencyKey).IsRequired();
        builder.Property(t => t.CreatedBy).IsRequired().HasMaxLength(100);
        builder.Property(t => t.UpdatedBy).HasMaxLength(100);

        builder.HasOne(t => t.Order)
            .WithMany(o => o.StatusTransactions)
            .HasForeignKey(t => t.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(t => t.OrderId);
        builder.HasIndex(t => t.IdempotencyKey).IsUnique();
    }
}
