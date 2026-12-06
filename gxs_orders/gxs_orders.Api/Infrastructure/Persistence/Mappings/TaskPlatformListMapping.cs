using gxs_orders.Api.Domain.Entities.Orders;
using gxs_orders.Api.Domain.Entities.TaskPlatform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gxs_orders.Api.Infrastructure.Persistence.Mappings;

public class TaskPlatformListMapping : IEntityTypeConfiguration<TaskPlatformList>
{
    public void Configure(EntityTypeBuilder<TaskPlatformList> builder)
    {
        builder.ToTable("TaskPlatformLists");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Platform).IsRequired().HasMaxLength(50);
        builder.Property(l => l.Status).IsRequired();
        builder.Property(l => l.ExternalListId).IsRequired().HasMaxLength(100);
        builder.Property(l => l.CreatedBy).IsRequired().HasMaxLength(100);
        builder.Property(l => l.UpdatedBy).HasMaxLength(100);

        builder.HasIndex(l => new { l.Platform, l.Status }).IsUnique();

        const string trello = "Trello";
        DateTime seedDate = new DateTime(2026, 12, 5);
        builder.HasData(
            new TaskPlatformList { Id = 1, Platform = trello, Status = OrderStatus.Recibida, ExternalListId = "6b14b480490b84a0a24ad257", CreatedAt = seedDate, CreatedBy = "system" },
            new TaskPlatformList { Id = 2, Platform = trello, Status = OrderStatus.EnRevision, ExternalListId = "6b14b485a69a4c9b0acf0ed8", CreatedAt = seedDate, CreatedBy = "system" },
            new TaskPlatformList { Id = 3, Platform = trello, Status = OrderStatus.Aprobada, ExternalListId = "6b14b48ad8e9dd16b2b050fc", CreatedAt = seedDate, CreatedBy = "system" },
            new TaskPlatformList { Id = 4, Platform = trello, Status = OrderStatus.EnProduccion, ExternalListId = "6b14b490ec6a495ec2e8259a", CreatedAt = seedDate, CreatedBy = "system" },
            new TaskPlatformList { Id = 5, Platform = trello, Status = OrderStatus.Enviada, ExternalListId = "6b14b492359b865fb0b01238", CreatedAt = seedDate, CreatedBy = "system" },
            new TaskPlatformList { Id = 6, Platform = trello, Status = OrderStatus.Entregada, ExternalListId = "6b14b496faf14d24892bd2ec", CreatedAt = seedDate, CreatedBy = "system" },
            new TaskPlatformList { Id = 7, Platform = trello, Status = OrderStatus.Rechazada, ExternalListId = "6b14b49b51a4c601d3073150", CreatedAt = seedDate, CreatedBy = "system" });
    }
}
