using Microsoft.Extensions.DependencyInjection;

namespace Aviator.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        const string licenceKey = "your-licence-key";

        services.AddMediatR(config =>
        {
            config.LicenseKey = licenceKey;
            config.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
        });

        return services;
    }
}
