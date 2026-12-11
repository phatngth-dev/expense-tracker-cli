using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExpenseTracker.Application.Infrastructure.Persistence;

#region JsonExpenseRepository.Expenses
public sealed partial class JsonExpenseRepository
{
    public Task<ErrorOr<Expense>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return id switch
        {
            <= 0 => Task.FromResult<ErrorOr<Expense>>(ExpenseErrors.Repository.IdRequired),
            _ => GetByIdCoreAsync(id, cancellationToken)
        };
    }

    private Task<ErrorOr<Expense>> GetByIdCoreAsync(
        int id,
        CancellationToken cancellationToken) =>
        WithLoadedDocumentAsync<Expense>(
            (document, _) => Task.FromResult<ErrorOr<Expense>>(FindExpense(document, id)),
            cancellationToken);

    private static ErrorOr<Expense> FindExpense(ExpenseStoreDocument document, int id)
    {
        return document.Expenses.FirstOrDefault(item => item.Id == id) switch
        {
            null => (ErrorOr<Expense>)ExpenseErrors.Repository.NotFound(id),
            { } found => (ErrorOr<Expense>)found
        };
    }

    public Task<ErrorOr<List<Expense>>> GetAllAsync(
        ExpenseFilter filter,
        CancellationToken cancellationToken = default) =>
        WithLoadedDocumentAsync<List<Expense>>(
            (document, _) => Task.FromResult<ErrorOr<List<Expense>>>(
                ApplyFilter(document.Expenses, filter)),
            cancellationToken);

    public Task<ErrorOr<Expense>> AddAsync(
        Expense expense,
        CancellationToken cancellationToken = default)
    {
        return ValidateNewExpense(expense)
            .ThenAsync(_ => AddCoreAsync(expense, cancellationToken));
    }

    private Task<ErrorOr<Expense>> AddCoreAsync(
        Expense expense,
        CancellationToken cancellationToken) =>
        WithLoadedDocumentAsync(
            (document, token) => AddToDocumentAsync(document, expense, token),
            cancellationToken);

    private Task<ErrorOr<Expense>> AddToDocumentAsync(
        ExpenseStoreDocument document,
        Expense expense,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var createdAt = expense.CreatedAt == default ? now : expense.CreatedAt;

        var stored = expense with
        {
            Id = expense.Id <= 0 ? document.NextExpenseId : expense.Id,
            Date = expense.Date == default ? DateOnly.FromDateTime(now) : expense.Date,
            CreatedAt = createdAt,
            UpdatedAt = expense.UpdatedAt == default ? createdAt : expense.UpdatedAt,
            Category = string.IsNullOrWhiteSpace(expense.Category)
                ? ExpenseConstraints.DefaultCategory
                : expense.Category
        };

        var copy = CopyDocument(document);
        copy.Expenses.Add(stored);
        copy.NextExpenseId = Math.Max(copy.NextExpenseId, stored.Id + 1);

        return document.Expenses.Any(item => item.Id == stored.Id) switch
        {
            true => Task.FromResult<ErrorOr<Expense>>(
                ExpenseErrors.Repository.DuplicateId(stored.Id)),
            false => SaveAsync(copy, cancellationToken)
                .Then(_ => (ErrorOr<Expense>)stored)
        };
    }

    public Task<ErrorOr<Updated>> UpdateAsync(
        Expense expense,
        CancellationToken cancellationToken = default)
    {
        return ValidateUpdatedExpense(expense)
            .ThenAsync(_ => UpdateCoreAsync(expense, cancellationToken));
    }

    private Task<ErrorOr<Updated>> UpdateCoreAsync(
        Expense expense,
        CancellationToken cancellationToken) =>
        WithLoadedDocumentAsync(
            (document, token) => UpdateInDocumentAsync(document, expense, token),
            cancellationToken);

    private Task<ErrorOr<Updated>> UpdateInDocumentAsync(
        ExpenseStoreDocument document,
        Expense expense,
        CancellationToken cancellationToken)
    {
        var existing = document.Expenses.FirstOrDefault(
            item => item.Id == expense.Id);

        return existing switch
        {
            null => Task.FromResult<ErrorOr<Updated>>(
                ExpenseErrors.Repository.NotFound(expense.Id)),
            _ => ReplaceExpenseInDocumentAsync(document, existing, expense, cancellationToken)
        };
    }

    private async Task<ErrorOr<Updated>> ReplaceExpenseInDocumentAsync(
        ExpenseStoreDocument document,
        Expense existing,
        Expense expense,
        CancellationToken cancellationToken)
    {
        var stored = expense with
        {
            CreatedAt = existing.CreatedAt,
            Date = expense.Date == default ? existing.Date : expense.Date,
            Category = string.IsNullOrWhiteSpace(expense.Category)
                ? ExpenseConstraints.DefaultCategory
                : expense.Category,
            UpdatedAt = expense.UpdatedAt == default
                ? DateTime.UtcNow
                : expense.UpdatedAt
        };

        var copy = CopyDocument(document);
        copy.Expenses[copy.Expenses.FindIndex(item => item.Id == stored.Id)] = stored;

        return await SaveAsync(copy, cancellationToken)
            .Then(_ => (ErrorOr<Updated>)Result.Updated);
    }

    public Task<ErrorOr<Deleted>> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return id switch
        {
            <= 0 => Task.FromResult<ErrorOr<Deleted>>(ExpenseErrors.Repository.IdRequired),
            _ => DeleteCoreAsync(id, cancellationToken)
        };
    }

    private Task<ErrorOr<Deleted>> DeleteCoreAsync(
        int id,
        CancellationToken cancellationToken) =>
        WithLoadedDocumentAsync(
            (document, token) => DeleteFromDocumentAsync(document, id, token),
            cancellationToken);

    private Task<ErrorOr<Deleted>> DeleteFromDocumentAsync(
        ExpenseStoreDocument document,
        int id,
        CancellationToken cancellationToken) =>
        document.Expenses.Any(item => item.Id == id) switch
        {
            false => Task.FromResult<ErrorOr<Deleted>>(
                ExpenseErrors.Repository.NotFound(id)),
            true => DeleteExpenseFromDocumentAsync(document, id, cancellationToken)
        };

    private async Task<ErrorOr<Deleted>> DeleteExpenseFromDocumentAsync(
        ExpenseStoreDocument document,
        int id,
        CancellationToken cancellationToken)
    {
        var copy = CopyDocument(document);
        copy.Expenses.RemoveAll(item => item.Id == id);

        return await SaveAsync(copy, cancellationToken)
            .Then(_ => (ErrorOr<Deleted>)Result.Deleted);
    }

    private static List<Expense> ApplyFilter(
        IEnumerable<Expense> expenses,
        ExpenseFilter filter)
    {
        return expenses
            .Where(filter.Matches)
            .OrderBy(expense => expense.Date)
            .ThenBy(expense => expense.Id)
            .ToList();
    }

    private static ErrorOr<Success> ValidateNewExpense(Expense? expense)
    {
        return expense switch
        {
            null => ExpenseErrors.Repository.ExpenseRequired,
            _ when string.IsNullOrWhiteSpace(expense.Description) =>
                ExpenseErrors.Repository.DescriptionRequired,
            _ when expense.Amount <= 0 =>
                ExpenseErrors.Repository.AmountInvalid,
            _ => Result.Success
        };
    }

    private static ErrorOr<Success> ValidateUpdatedExpense(Expense? expense)
    {
        return expense switch
        {
            null => ExpenseErrors.Repository.ExpenseRequired,
            _ when expense.Id <= 0 => ExpenseErrors.Repository.IdRequired,
            _ when string.IsNullOrWhiteSpace(expense.Description) =>
                ExpenseErrors.Repository.DescriptionRequired,
            _ when expense.Amount <= 0 =>
                ExpenseErrors.Repository.AmountInvalid,
            _ => Result.Success
        };
    }


}
#endregion