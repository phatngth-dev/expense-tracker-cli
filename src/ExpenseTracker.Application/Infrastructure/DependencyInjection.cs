using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure.Configuration;
using ExpenseTracker.Application.Infrastructure.Persistence;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ExpenseTracker.Application.Infrastructure;

#region DependencyInjection
public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.TryAddSingleton<IExpenseTrackerStorage>(_ =>
            new ExpenseTrackerStorage(configuration));

        services.TryAddSingleton<JsonExpenseRepository>(sp =>
            new JsonExpenseRepository(
                sp.GetRequiredService<IExpenseTrackerStorage>()));

        // One store instance behind every per-resource contract and the facade.
        services.TryAddSingleton<IExpenseRepository>(sp =>
            sp.GetRequiredService<JsonExpenseRepository>());
        services.TryAddSingleton<IBudgetRepository>(sp =>
            sp.GetRequiredService<JsonExpenseRepository>());
        services.TryAddSingleton<IExpenseTrackerRepository>(sp =>
            sp.GetRequiredService<JsonExpenseRepository>());

        return services;
    }
}
#endregion