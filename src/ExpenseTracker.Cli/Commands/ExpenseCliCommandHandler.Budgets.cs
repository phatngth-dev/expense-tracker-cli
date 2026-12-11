using System.Globalization;
using System.Text;

using ErrorOr;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Common.Messages;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Features.Budgets;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Application.Features.Exports;
using ExpenseTracker.Cli.Formatting;
using ExpenseTracker.Cli.Messages;
using ExpenseTracker.Cli.Parsing;

namespace ExpenseTracker.Cli.Commands;

#region ExpenseCliCommandHandler.Budgets
public sealed partial class ExpenseCliCommandHandler
{
    public async Task<int> SetBudgetAsync(
        string? monthValue,
        string? yearValue,
        string? amountValue,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        return await ParseSetBudgetArguments(monthValue, yearValue, amountValue)
            .MatchAsync(
                request => ExecuteSetBudgetAsync(request, output, error, cancellationToken),
                errors => Task.FromResult(WriteUsageErrors(errors, error)));
    }

    private static ErrorOr<SetBudget.Request> ParseSetBudgetArguments(
        string? monthValue,
        string? yearValue,
        string? amountValue) =>
        ParseMonth(monthValue, required: true).Then(month =>
            ParseYear(yearValue).Then(year =>
                ParseAmount(amountValue).Then(amount =>
                    new SetBudget.Request(year, month!.Value, amount))));

    private async Task<int> ExecuteSetBudgetAsync(
        SetBudget.Request request,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken)
    {
        var result = await _setBudgetHandler.HandleAsync(
            request,
            cancellationToken);

        return result.Match(
            budget =>
            {
                WriteSuccess(
                    output,
                    BudgetMessages.BudgetSet,
                    ExpenseFormatter.PeriodLabel(budget.Month, budget.Year),
                    ExpenseFormatter.Money(budget.Amount));

                return ExitCodes.Success;
            },
            errors => WriteErrors(errors, error));
    }

    public async Task<int> ListBudgetsAsync(
        string? yearValue,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        return await ParseYear(yearValue)
            .MatchAsync(
                async filterYear =>
                {
                    var result = await _listBudgetsHandler.HandleAsync(
                        cancellationToken);

                    return result.Match(
                        budgets =>
                        {
                            var filtered = budgets
                                .Where(budget =>
                                    filterYear is null || budget.Year == filterYear.Value)
                                .ToList();

                            ExpenseFormatter.WriteBudgets(filtered, output);
                            return ExitCodes.Success;
                        },
                        errors => WriteErrors(errors, error));
                },
                errors => Task.FromResult(WriteUsageErrors(errors, error)));
    }

    public async Task<int> RemoveBudgetAsync(
        string? monthValue,
        string? yearValue,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        return await ParseMonth(monthValue, required: true)
            .Then(month => ParseYear(yearValue)
                .Then(year => new RemoveBudget.Request(year, month!.Value)))
            .MatchAsync(
                request => ExecuteRemoveBudgetAsync(request, output, error, cancellationToken),
                errors => Task.FromResult(WriteUsageErrors(errors, error)));
    }

    private async Task<int> ExecuteRemoveBudgetAsync(
        RemoveBudget.Request request,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken)
    {
        var result = await _removeBudgetHandler.HandleAsync(
            request,
            cancellationToken);

        return result.Match(
            _ =>
            {
                var resolvedYear = request.Year ??
                    _timeProvider.GetLocalNow().Year;

                WriteSuccess(
                    output,
                    BudgetMessages.BudgetRemoved,
                    ExpenseFormatter.PeriodLabel(request.Month, resolvedYear));

                return ExitCodes.Success;
            },
            errors => WriteErrors(errors, error));
    }
}
#endregion