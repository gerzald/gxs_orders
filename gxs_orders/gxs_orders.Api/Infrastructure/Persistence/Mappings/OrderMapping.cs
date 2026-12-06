using gxs_orders.Api.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gxs_orders.Api.Infrastructure.Persistence.Mappings;

public class OrderMapping : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Description).HasMaxLength(2000);
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.TaskId).HasMaxLength(100);
        builder.Property(o => o.CreatedBy).IsRequired().HasMaxLength(100);
        builder.Property(o => o.UpdatedBy).HasMaxLength(100);

        builder.HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => o.CustomerId);
        builder.HasIndex(o => o.Status);
        builder.HasIndex(o => o.TaskId).IsUnique().HasFilter("[TaskId] IS NOT NULL");

        DateTime seedDate = new DateTime(2026, 12, 5);
        builder.HasData(
            new Order { Id = 1, CustomerId = 1, OrderDate = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc), Description = "Pedido de camisetas y tazas", Status = OrderStatus.Recibida, CreatedAt = seedDate, CreatedBy = "system" },
            new Order { Id = 2, CustomerId = 2, OrderDate = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc), Description = "Pedido de pósters", Status = OrderStatus.EnProduccion, CreatedAt = seedDate, CreatedBy = "system" },
            new Order { Id = 3, CustomerId = 3, OrderDate = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc), Description = "Pedido mixto", Status = OrderStatus.Entregada, CreatedAt = seedDate, CreatedBy = "system" });
    }
}
