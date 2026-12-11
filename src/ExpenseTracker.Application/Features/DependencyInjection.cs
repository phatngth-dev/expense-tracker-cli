using ExpenseTracker.Application.Features.Budgets;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Application.Features.Exports;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ExpenseTracker.Application.Features;

#region DependencyInjection
public static class FeaturesDependencyInjection
{
    public static IServiceCollection AddFeatures(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.TryAddSingleton<AddExpense.Handler>();
        services.TryAddSingleton<ListExpenses.Handler>();
        services.TryAddSingleton<UpdateExpense.Handler>();
        services.TryAddSingleton<DeleteExpense.Handler>();
        services.TryAddSingleton<SummarizeExpenses.Handler>();
        services.TryAddSingleton<ExportExpenses.Handler>();
        services.TryAddSingleton<SetBudget.Handler>();
        services.TryAddSingleton<ListBudgets.Handler>();
        services.TryAddSingleton<RemoveBudget.Handler>();

        return services;
    }
}
#endregion