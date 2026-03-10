using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace QebeleEShop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(c=>c.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
        return services;
    }
}
