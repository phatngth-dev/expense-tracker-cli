using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExpenseTracker.Application.Infrastructure.Persistence;

#region JsonExpenseRepository.Budgets
public sealed partial class JsonExpenseRepository
{
    public Task<ErrorOr<List<Budget>>> GetBudgetsAsync(
        CancellationToken cancellationToken = default) =>
        WithLoadedDocumentAsync<List<Budget>>(
            (document, _) => Task.FromResult<ErrorOr<List<Budget>>>(
                document.Budgets
                    .OrderBy(budget => budget.Year)
                    .ThenBy(budget => budget.Month)
                    .ToList()),
            cancellationToken);

    public Task<ErrorOr<Budget?>> FindBudgetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return ValidateBudgetKey(year, month)
            .ThenAsync(_ => FindBudgetCoreAsync(year, month, cancellationToken));
    }

    private Task<ErrorOr<Budget?>> FindBudgetCoreAsync(
        int year,
        int month,
        CancellationToken cancellationToken) =>
        WithLoadedDocumentAsync<Budget?>(
            (document, _) => Task.FromResult<ErrorOr<Budget?>>(FindBudget(document, year, month)),
            cancellationToken);

    private static ErrorOr<Budget?> FindBudget(
        ExpenseStoreDocument document,
        int year,
        int month)
    {
        var budget = document.Budgets.FirstOrDefault(
            item => item.Year == year && item.Month == month);

        return budget switch
        {
            null => (ErrorOr<Budget?>)(Budget?)null,
            _ => (ErrorOr<Budget?>)budget
        };
    }

    public Task<ErrorOr<Budget>> SetBudgetAsync(
        Budget budget,
        CancellationToken cancellationToken = default)
    {
        return ValidateBudgetForWrite(budget)
            .ThenAsync(_ => SetBudgetCoreAsync(budget, cancellationToken));
    }

    private Task<ErrorOr<Budget>> SetBudgetCoreAsync(
        Budget budget,
        CancellationToken cancellationToken) =>
        WithLoadedDocumentAsync(
            (document, token) => SetBudgetInDocumentAsync(document, budget, token),
            cancellationToken);

    private async Task<ErrorOr<Budget>> SetBudgetInDocumentAsync(
        ExpenseStoreDocument document,
        Budget budget,
        CancellationToken cancellationToken)
    {
        var index = document.Budgets.FindIndex(
            item => item.Year == budget.Year && item.Month == budget.Month);
        var now = DateTime.UtcNow;

        var stored = budget with
        {
            CreatedAt = index >= 0
                ? document.Budgets[index].CreatedAt
                : budget.CreatedAt == default ? now : budget.CreatedAt,
            UpdatedAt = budget.UpdatedAt == default ? now : budget.UpdatedAt
        };

        var copy = CopyDocument(document);

        switch (index)
        {
            case >= 0:
                copy.Budgets[index] = stored;
                break;
            default:
                copy.Budgets.Add(stored);
                break;
        }

        return await SaveAsync(copy, cancellationToken)
            .Then(_ => (ErrorOr<Budget>)stored);
    }

    public Task<ErrorOr<Deleted>> DeleteBudgetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return ValidateBudgetKey(year, month)
            .ThenAsync(_ => DeleteBudgetCoreAsync(year, month, cancellationToken));
    }

    private Task<ErrorOr<Deleted>> DeleteBudgetCoreAsync(
        int year,
        int month,
        CancellationToken cancellationToken) =>
        WithLoadedDocumentAsync(
            (document, token) => DeleteBudgetFromDocumentAsync(document, year, month, token),
            cancellationToken);

    private Task<ErrorOr<Deleted>> DeleteBudgetFromDocumentAsync(
        ExpenseStoreDocument document,
        int year,
        int month,
        CancellationToken cancellationToken) =>
        document.Budgets.Any(item => item.Year == year && item.Month == month) switch
        {
            false => Task.FromResult<ErrorOr<Deleted>>(
                BudgetErrors.Repository.BudgetNotFound(year, month)),
            true => DeleteBudgetItemFromDocumentAsync(
                document,
                year,
                month,
                cancellationToken)
        };

    private async Task<ErrorOr<Deleted>> DeleteBudgetItemFromDocumentAsync(
        ExpenseStoreDocument document,
        int year,
        int month,
        CancellationToken cancellationToken)
    {
        var copy = CopyDocument(document);
        copy.Budgets.RemoveAll(
            item => item.Year == year && item.Month == month);

        return await SaveAsync(copy, cancellationToken)
            .Then(_ => (ErrorOr<Deleted>)Result.Deleted);
    }

    private static ErrorOr<Success> ValidateBudgetForWrite(Budget? budget)
    {
        return budget switch
        {
            null => BudgetErrors.Repository.BudgetRequired,
            _ => ValidateBudgetKey(budget.Year, budget.Month)
                .FailIf(
                    _ => budget.Amount <= 0,
                    BudgetErrors.Amount.Positive.Error)
        };
    }

    private static ErrorOr<Success> ValidateBudgetKey(int year, int month)
    {
        return CalendarValidation.ValidateYear(year)
            .Then(_ => CalendarValidation.ValidateMonth(month));
    }


}
#endregion