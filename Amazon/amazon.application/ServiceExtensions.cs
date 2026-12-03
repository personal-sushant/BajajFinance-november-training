using amazon.application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace amazon.application;

public static  class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection services )
    {
        services.AddScoped<ProductService>();
        services.AddScoped<CategoryService>();
        services.AddScoped<CartService>();
        services.AddScoped<CartItemsService>();
        services.AddScoped<CommonQueriesService>();
        return services;
    }
}
