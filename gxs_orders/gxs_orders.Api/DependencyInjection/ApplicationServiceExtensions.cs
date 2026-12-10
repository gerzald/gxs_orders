using FluentValidation;
using gxs_orders.Api.Application.Orders;
using gxs_orders.Api.Application.Orders.Events;
using gxs_orders.Api.Application.Orders.Integrations;
using gxs_orders.Api.Application.Orders.Observers;
using gxs_orders.Api.Application.Orders.States;
using gxs_orders.Api.Application.Orders.Webhooks;
using gxs_orders.Api.Application.Products;
using gxs_orders.Api.Application.Products.Factories;
using gxs_orders.Api.Application.Products.Validators;
using gxs_orders.Api.Application.SeriesNumericas;
using gxs_orders.Api.Controllers.Webhooks;

namespace gxs_orders.Api.DependencyInjection;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

        services.AddTransient<IProductFactory, TShirtFactory>();
        services.AddTransient<IProductFactory, MugFactory>();
        services.AddTransient<IProductFactory, PosterFactory>();
        services.AddTransient<IProductFactoryResolver, ProductFactoryResolver>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderStatusPublisher, OrderStatusPublisher>();
        services.AddScoped<IOrderStatusObserver, TaskPlatformOrderStatusObserver>();
        services.AddScoped<IOrderStatusObserver, LoggingOrderStatusObserver>();
        services.AddScoped<ITaskPlatformSynchronizer, TaskPlatformSynchronizer>();
        services.AddScoped<ITaskPlatformWebhookService, TaskPlatformWebhookService>();
        services.AddScoped<TaskPlatformSignatureFilter>();
        services.AddTransient<IOrderState, RecibidaState>();
        services.AddTransient<IOrderState, EnRevisionState>();
        services.AddTransient<IOrderState, AprobadaState>();
        services.AddTransient<IOrderState, EnProduccionState>();
        services.AddTransient<IOrderState, EnviadaState>();
        services.AddTransient<IOrderState, EntregadaState>();
        services.AddTransient<IOrderState, RechazadaState>();
        services.AddTransient<IOrderStateResolver, OrderStateResolver>();
        services.AddScoped<IOrderService, OrderService>();

        // bonus 2
        services.AddTransient<IFibonacciService, FibonacciService>();

        return services;
    }
}
