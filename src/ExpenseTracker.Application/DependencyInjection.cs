using ExpenseTracker.Application.Features;
using ExpenseTracker.Application.Infrastructure;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ExpenseTracker.Application;

#region DependencyInjection
public static class ApplicationDependencyInjection
{
    /// <summary>
    /// Registers the application feature handlers, the JSON repository and the
    /// shared services they depend on.
    /// </summary>
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.TryAddSingleton(TimeProvider.System);

        services.AddFeatures(configuration);
        services.AddInfrastructure(configuration);

        return services;
    }
}
#endregion