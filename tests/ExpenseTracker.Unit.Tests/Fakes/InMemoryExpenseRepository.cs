using ErrorOr;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Common.Messages;
using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Tests.Fakes;

#region InMemoryExpenseRepository
/// <summary>
/// An in-memory implementation of <see cref="IExpenseRepository"/> used to
/// test handlers without touching the file system.
/// </summary>
public sealed class InMemoryExpenseRepository : IExpenseTrackerRepository
{
    private readonly List<Expense> _expenses = [];
    private readonly List<Budget> _budgets = [];
    private int _nextId = 1;

    public string FilePath => "(in-memory)";

    public IReadOnlyList<Expense> Items => _expenses;

    public IReadOnlyList<Budget> Budgets => _budgets;

    public Task<ErrorOr<List<Expense>>> GetAllAsync(
        ExpenseFilter filter,
        CancellationToken cancellationToken = default)
    {
        var results = _expenses
            .Where(filter.Matches)
            .OrderBy(expense => expense.Date)
            .ThenBy(expense => expense.Id)
            .ToList();

        return Task.FromResult<ErrorOr<List<Expense>>>(results);
    }

    public Task<ErrorOr<Expense>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var expense = _expenses.FirstOrDefault(item => item.Id == id);

        if (expense is null)
        {
            return Task.FromResult<ErrorOr<Expense>>(
                ExpenseErrors.Repository.NotFound(id));
        }

        return Task.FromResult<ErrorOr<Expense>>(expense);
    }

    public Task<ErrorOr<Expense>> AddAsync(
        Expense expense,
        CancellationToken cancellationToken = default)
    {
        if (expense is null)
        {
            return Task.FromResult<ErrorOr<Expense>>(
                ExpenseErrors.Repository.ExpenseRequired);
        }

        if (string.IsNullOrWhiteSpace(expense.Description))
        {
            return Task.FromResult<ErrorOr<Expense>>(
                ExpenseErrors.Repository.DescriptionRequired);
        }

        if (expense.Amount <= 0)
        {
            return Task.FromResult<ErrorOr<Expense>>(
                ExpenseErrors.Repository.AmountInvalid);
        }

        var now = DateTime.UtcNow;
        var createdAt = expense.CreatedAt == default ? now : expense.CreatedAt;

        var stored = expense with
        {
            Id = expense.Id <= 0 ? _nextId++ : expense.Id,
            Date = expense.Date == default ? DateOnly.FromDateTime(now) : expense.Date,
            CreatedAt = createdAt,
            UpdatedAt = expense.UpdatedAt == default ? createdAt : expense.UpdatedAt,
            Category = string.IsNullOrWhiteSpace(expense.Category)
                ? ExpenseConstraints.DefaultCategory
                : expense.Category
        };

        if (expense.Id > 0)
        {
            _nextId = Math.Max(_nextId, stored.Id + 1);
        }

        if (_expenses.Any(item => item.Id == stored.Id))
        {
            return Task.FromResult<ErrorOr<Expense>>(
                ExpenseErrors.Repository.DuplicateId(stored.Id));
        }

        _expenses.Add(stored);

        return Task.FromResult<ErrorOr<Expense>>(stored);
    }

    public Task<ErrorOr<Updated>> UpdateAsync(
        Expense expense,
        CancellationToken cancellationToken = default)
    {
        if (expense is null || expense.Id <= 0)
        {
            return Task.FromResult<ErrorOr<Updated>>(
                ExpenseErrors.Repository.IdRequired);
        }

        var index = _expenses.FindIndex(item => item.Id == expense.Id);

        if (index == -1)
        {
            return Task.FromResult<ErrorOr<Updated>>(
                ExpenseErrors.Repository.NotFound(expense.Id));
        }

        var stored = expense with
        {
            CreatedAt = _expenses[index].CreatedAt,
            Date = expense.Date == default ? _expenses[index].Date : expense.Date,
            Category = string.IsNullOrWhiteSpace(expense.Category)
                ? ExpenseConstraints.DefaultCategory
                : expense.Category,
            UpdatedAt = expense.UpdatedAt == default
                ? DateTime.UtcNow
                : expense.UpdatedAt
        };

        _expenses[index] = stored;

        return Task.FromResult<ErrorOr<Updated>>(Result.Updated);
    }

    public Task<ErrorOr<Deleted>> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return Task.FromResult<ErrorOr<Deleted>>(
                ExpenseErrors.Repository.IdRequired);
        }

        var removed = _expenses.RemoveAll(item => item.Id == id);

        if (removed == 0)
        {
            return Task.FromResult<ErrorOr<Deleted>>(
                ExpenseErrors.Repository.NotFound(id));
        }

        return Task.FromResult<ErrorOr<Deleted>>(Result.Deleted);
    }

    public Task<ErrorOr<List<Budget>>> GetBudgetsAsync(
        CancellationToken cancellationToken = default)
    {
        var budgets = _budgets
            .OrderBy(budget => budget.Year)
            .ThenBy(budget => budget.Month)
            .ToList();

        return Task.FromResult<ErrorOr<List<Budget>>>(budgets);
    }

    public Task<ErrorOr<Budget?>> FindBudgetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        var budget = _budgets.FirstOrDefault(
            item => item.Year == year && item.Month == month);

        return Task.FromResult<ErrorOr<Budget?>>(
            budget is null ? null : budget);
    }

    public Task<ErrorOr<Budget>> SetBudgetAsync(
        Budget budget,
        CancellationToken cancellationToken = default)
    {
        if (budget is null)
        {
            return Task.FromResult<ErrorOr<Budget>>(
                BudgetErrors.Repository.BudgetRequired);
        }

        if (budget.Amount <= 0)
        {
            return Task.FromResult<ErrorOr<Budget>>(
                BudgetErrors.Amount.Positive.Error);
        }

        var index = _budgets.FindIndex(
            item => item.Year == budget.Year && item.Month == budget.Month);

        var now = DateTime.UtcNow;

        var stored = budget with
        {
            CreatedAt = index >= 0
                ? _budgets[index].CreatedAt
                : budget.CreatedAt == default ? now : budget.CreatedAt,
            UpdatedAt = budget.UpdatedAt == default ? now : budget.UpdatedAt
        };

        if (index >= 0)
        {
            _budgets[index] = stored;
        }
        else
        {
            _budgets.Add(stored);
        }

        return Task.FromResult<ErrorOr<Budget>>(stored);
    }

    public Task<ErrorOr<Deleted>> DeleteBudgetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        var removed = _budgets.RemoveAll(
            item => item.Year == year && item.Month == month);

        if (removed == 0)
        {
            return Task.FromResult<ErrorOr<Deleted>>(
                BudgetErrors.Repository.BudgetNotFound(year, month));
        }

        return Task.FromResult<ErrorOr<Deleted>>(Result.Deleted);
    }




}
#endregion