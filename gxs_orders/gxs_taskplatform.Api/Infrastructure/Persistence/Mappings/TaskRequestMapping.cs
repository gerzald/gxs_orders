using gxs_taskplatform.Api.Domain.Entities.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gxs_taskplatform.Api.Infrastructure.Persistence.Mappings;

public class TaskRequestMapping : IEntityTypeConfiguration<TaskRequest>
{
    public void Configure(EntityTypeBuilder<TaskRequest> builder)
    {
        builder.ToTable("TaskRequests");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.IdempotencyKey).IsRequired().HasMaxLength(200);
        builder.Property(r => r.Operation).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.TaskId).HasMaxLength(100);
        builder.Property(r => r.CallbackUrl).IsRequired().HasMaxLength(2048);
        builder.Property(r => r.RequestBody).IsRequired();
        builder.Property(r => r.RequestHash).IsRequired().HasMaxLength(64);
        builder.Property(r => r.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.Error).HasMaxLength(2000);
        builder.Property(r => r.CreatedBy).IsRequired().HasMaxLength(100);
        builder.Property(r => r.UpdatedBy).HasMaxLength(100);

        builder.HasIndex(r => r.IdempotencyKey).IsUnique();
    }
}
