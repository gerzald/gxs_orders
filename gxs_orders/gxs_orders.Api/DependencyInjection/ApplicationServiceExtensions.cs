using FluentValidation;
using gxs_orders.Api.Application.Orders;
using gxs_orders.Api.Application.Orders.States;
using gxs_orders.Api.Application.Products;
using gxs_orders.Api.Application.Products.Factories;
using gxs_orders.Api.Application.Products.Validators;

namespace gxs_orders.Api.DependencyInjection;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

        services.AddSingleton<IProductFactory, TShirtFactory>();
        services.AddSingleton<IProductFactory, MugFactory>();
        services.AddSingleton<IProductFactory, PosterFactory>();
        services.AddSingleton<IProductFactoryResolver, ProductFactoryResolver>();
        services.AddScoped<IProductService, ProductService>();
        services.AddSingleton<IOrderState, RecibidaState>();
        services.AddSingleton<IOrderState, EnRevisionState>();
        services.AddSingleton<IOrderState, AprobadaState>();
        services.AddSingleton<IOrderState, EnProduccionState>();
        services.AddSingleton<IOrderState, EnviadaState>();
        services.AddSingleton<IOrderState, EntregadaState>();
        services.AddSingleton<IOrderState, RechazadaState>();
        services.AddSingleton<IOrderStateResolver, OrderStateResolver>();
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}
