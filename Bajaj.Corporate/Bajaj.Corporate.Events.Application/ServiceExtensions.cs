
using Microsoft.Extensions.DependencyInjection;
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Application.Services;

namespace Bajaj.Corporate.Events.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection services)
    {
        services.AddScoped<UserService>();
        services.AddScoped<RoleService>();
        services.AddScoped<OrganizationService>();
        services.AddScoped<DepartmentService>();
        services.AddScoped<EventCategoryService>();
        services.AddScoped<VenueService>();
        services.AddScoped<EventService>();
        services.AddScoped<EmployeeService>();
        services.AddScoped<EventSessionService>();
        services.AddScoped<EventRegistrationService>();
        services.AddScoped<SecurityService>();
 
        services.AddScoped<ITokentGenerator, TokenGeneratorService>();

        return services;
    }
}
