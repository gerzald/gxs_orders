using gxs.core.Persistence;
using gxs_orders.Api.Domain.Entities.Customers;
using gxs_orders.Api.Domain.Entities.Orders;
using gxs_orders.Api.Domain.Entities.Products;
using gxs_orders.Api.Domain.Entities.TaskPlatform;
using gxs_orders.Api.Infrastructure.Persistence.Mappings;
using Microsoft.EntityFrameworkCore;

namespace gxs_orders.Api.Infrastructure.Persistence;

public class OrdersDbContext(DbContextOptions<OrdersDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<OrderAttachment> OrderAttachments => Set<OrderAttachment>();
    public DbSet<OrderStatusTransaction> OrderStatusTransactions => Set<OrderStatusTransaction>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<TaskPlatformList> TaskPlatformLists => Set<TaskPlatformList>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CustomerMapping());
        modelBuilder.ApplyConfiguration(new OrderMapping());
        modelBuilder.ApplyConfiguration(new OrderDetailMapping());
        modelBuilder.ApplyConfiguration(new OrderAttachmentMapping());
        modelBuilder.ApplyConfiguration(new OrderStatusTransactionMapping());
        modelBuilder.ApplyConfiguration(new ProductMapping());
        modelBuilder.ApplyConfiguration(new TShirtMapping());
        modelBuilder.ApplyConfiguration(new MugMapping());
        modelBuilder.ApplyConfiguration(new PosterMapping());
        modelBuilder.ApplyConfiguration(new TaskPlatformListMapping());
    }
}
