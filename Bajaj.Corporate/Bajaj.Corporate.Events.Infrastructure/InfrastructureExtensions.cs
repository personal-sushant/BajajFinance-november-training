
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Bajaj.Corporate.Events.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureRegistrations(this IServiceCollection services)
    {
        services.AddScoped<ICommonRepository<User>,CommonRepository<User>>();
        services.AddScoped<ICommonRepository<Role>, CommonRepository<Role>>();
        services.AddScoped<ICommonRepository<Organization>, CommonRepository<Organization>>();
        services.AddScoped<ICommonRepository<Department>, CommonRepository<Department>>();
        services.AddScoped<ICommonRepository<EventCategory>, CommonRepository<EventCategory>>();
        services.AddScoped<ICommonRepository<Venue>, CommonRepository<Venue>>();
        services.AddScoped<ICommonRepository<Event>, CommonRepository<Event>>();
        services.AddScoped<ICommonRepository<Employee>, CommonRepository<Employee>>();
        services.AddScoped<ICommonRepository<EventSession>, CommonRepository<EventSession>>();
        services.AddScoped<ICommonRepository<EventRegistration>, CommonRepository<EventRegistration>>();
        services.AddScoped<ISecurityRepository, SecurityRepository>();

        

         
       
        return services;
    }
}
