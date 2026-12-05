using gxs_orders.Api.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gxs_orders.Api.Infrastructure.Persistence.Mappings;

public class OrderDetailMapping : IEntityTypeConfiguration<OrderDetail>
{
    public void Configure(EntityTypeBuilder<OrderDetail> builder)
    {
        builder.ToTable("OrderDetails");
        builder.HasKey(d => new { d.OrderId, d.ProductId });

        builder.Property(d => d.Price).HasColumnType("decimal(18,2)");

        builder.HasOne(d => d.Order)
            .WithMany(o => o.OrderDetails)
            .HasForeignKey(d => d.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.Product)
            .WithMany()
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new OrderDetail { OrderId = 1, ProductId = 1, Quantity = 2, Price = 19.99m },
            new OrderDetail { OrderId = 1, ProductId = 3, Quantity = 1, Price = 9.99m },
            new OrderDetail { OrderId = 2, ProductId = 5, Quantity = 3, Price = 14.99m },
            new OrderDetail { OrderId = 2, ProductId = 6, Quantity = 1, Price = 24.99m },
            new OrderDetail { OrderId = 3, ProductId = 2, Quantity = 1, Price = 29.99m },
            new OrderDetail { OrderId = 3, ProductId = 4, Quantity = 2, Price = 12.99m });
    }
}
