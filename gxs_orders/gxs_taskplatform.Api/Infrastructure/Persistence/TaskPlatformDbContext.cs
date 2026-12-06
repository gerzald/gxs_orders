using gxs.core.Persistence;
using gxs_taskplatform.Api.Domain.Entities.Tasks;
using gxs_taskplatform.Api.Infrastructure.Persistence.Mappings;
using Microsoft.EntityFrameworkCore;

namespace gxs_taskplatform.Api.Infrastructure.Persistence;

public class TaskPlatformDbContext(DbContextOptions<TaskPlatformDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<TaskRequest> TaskRequests => Set<TaskRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new TaskRequestMapping());
    }
}
