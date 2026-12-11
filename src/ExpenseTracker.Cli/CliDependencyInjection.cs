using ExpenseTracker.Cli.Commands;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli;

#region CliDependencyInjection
public static class CliDependencyInjection
{
    public static IServiceCollection AddCli(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<ExpenseCliCommandHandler>();
        services.AddSingleton<ExpenseTrackerCli>();

        return services;
    }
}
#endregion