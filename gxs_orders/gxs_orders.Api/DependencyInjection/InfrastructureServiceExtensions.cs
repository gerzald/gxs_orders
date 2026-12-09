using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;
using gxs.core.Persistence;
using gxs.core.Web;
using gxs_orders.Api.Application.Customers;
using gxs_orders.Api.Application.Orders;
using gxs_orders.Api.Application.Products;
using gxs_orders.Api.Infrastructure.Persistence;
using gxs_orders.Api.Infrastructure.Repositories.Customers;
using gxs_orders.Api.Infrastructure.Repositories.Orders;
using gxs_orders.Api.Infrastructure.Repositories.Products;
using gxs_orders.Api.Infrastructure.Repositories.TaskPlatform;
using Microsoft.EntityFrameworkCore;

namespace gxs_orders.Api.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<OrdersDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("OrdersDb")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<OrdersDbContext>());

        services.AddHealthChecks()
            .AddDbContextCheck<OrdersDbContext>("orders-db", tags: [HealthCheckExtensions.ReadyTag]);

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderStatusTransactionRepository, OrderStatusTransactionRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ITaskPlatformListRepository, TaskPlatformListRepository>();

        return services;
    }
}
