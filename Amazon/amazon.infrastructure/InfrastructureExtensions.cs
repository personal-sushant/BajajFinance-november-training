using amazon.application.Contracts;
using amazon.domain;
using amazon.domain.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace amazon.infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureRegistrations(this IServiceCollection services)
    {
        services.AddScoped<ICommonRepository<Product>,CommonRepository<Product>>();
        services.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();

        services.AddScoped<ICommonRepository<Cart>, CommonRepository<Cart>>();
        services.AddScoped<ICommonRepository<CartItem>, CommonRepository<CartItem>>();
        services.AddScoped<ICommonRepository<YourCartVM>, CommonRepository<YourCartVM>>();

        // Missing registration
        services.AddScoped<ICommonQueriesRepository, CommonQueriesRepository>();
        return services;
    }
}
