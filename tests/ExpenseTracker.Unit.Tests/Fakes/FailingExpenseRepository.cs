using ErrorOr;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Tests.Fakes;

#region FailingExpenseRepository
/// <summary>
/// Delegates to <see cref="InMemoryExpenseRepository"/> but can fail specific
/// operations on demand. This keeps handler failure-path tests explicit.
/// </summary>
public sealed class FailingExpenseRepository : IExpenseTrackerRepository
{
    private readonly InMemoryExpenseRepository _inner = new();

    public Error Failure { get; set; } = Error.Unexpected(
        code: "test.repository.failure",
        description: "Simulated repository failure.");

    public bool FailGetAll { get; set; }

    public bool FailGetById { get; set; }

    public bool FailAdd { get; set; }

    public bool FailUpdate { get; set; }

    public bool FailDelete { get; set; }

    public bool FailGetBudgets { get; set; }

    public bool FailFindBudget { get; set; }

    public bool FailSetBudget { get; set; }

    public bool FailDeleteBudget { get; set; }

    public string FilePath => _inner.FilePath;

    public IReadOnlyList<Expense> Items => _inner.Items;

    public IReadOnlyList<Budget> Budgets => _inner.Budgets;

    public Task<ErrorOr<List<Expense>>> GetAllAsync(
        ExpenseFilter filter,
        CancellationToken cancellationToken = default)
    {
        return FailGetAll
            ? Task.FromResult<ErrorOr<List<Expense>>>(Failure)
            : _inner.GetAllAsync(filter, cancellationToken);
    }

    public Task<ErrorOr<Expense>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return FailGetById
            ? Task.FromResult<ErrorOr<Expense>>(Failure)
            : _inner.GetByIdAsync(id, cancellationToken);
    }

    public Task<ErrorOr<Expense>> AddAsync(
        Expense expense,
        CancellationToken cancellationToken = default)
    {
        return FailAdd
            ? Task.FromResult<ErrorOr<Expense>>(Failure)
            : _inner.AddAsync(expense, cancellationToken);
    }

    public Task<ErrorOr<Updated>> UpdateAsync(
        Expense expense,
        CancellationToken cancellationToken = default)
    {
        return FailUpdate
            ? Task.FromResult<ErrorOr<Updated>>(Failure)
            : _inner.UpdateAsync(expense, cancellationToken);
    }

    public Task<ErrorOr<Deleted>> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return FailDelete
            ? Task.FromResult<ErrorOr<Deleted>>(Failure)
            : _inner.DeleteAsync(id, cancellationToken);
    }

    public Task<ErrorOr<List<Budget>>> GetBudgetsAsync(
        CancellationToken cancellationToken = default)
    {
        return FailGetBudgets
            ? Task.FromResult<ErrorOr<List<Budget>>>(Failure)
            : _inner.GetBudgetsAsync(cancellationToken);
    }

    public Task<ErrorOr<Budget?>> FindBudgetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return FailFindBudget
            ? Task.FromResult<ErrorOr<Budget?>>(Failure)
            : _inner.FindBudgetAsync(year, month, cancellationToken);
    }

    public Task<ErrorOr<Budget>> SetBudgetAsync(
        Budget budget,
        CancellationToken cancellationToken = default)
    {
        return FailSetBudget
            ? Task.FromResult<ErrorOr<Budget>>(Failure)
            : _inner.SetBudgetAsync(budget, cancellationToken);
    }

    public Task<ErrorOr<Deleted>> DeleteBudgetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return FailDeleteBudget
            ? Task.FromResult<ErrorOr<Deleted>>(Failure)
            : _inner.DeleteBudgetAsync(year, month, cancellationToken);
    }
}
#endregion