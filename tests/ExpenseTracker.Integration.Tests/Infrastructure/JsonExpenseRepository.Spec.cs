using System.Text.Json;

using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure.Persistence;
using ExpenseTracker.Integration.Tests.Fakes;

using Xunit;

namespace ExpenseTracker.Integration.Tests.Infrastructure;

#region JsonExpenseRepository.Spec
public sealed partial class JsonExpenseRepositorySpec : IDisposable
{
    private readonly string _directory;

    public JsonExpenseRepositorySpec()
    {
        _directory = Path.Combine(
            Path.GetTempPath(),
            "expense-tracker-tests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_directory);
    }

    private string FilePath => Path.Combine(_directory, "expenses.json");

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private JsonExpenseRepository CreateRepository()
    {
        return new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath));
    }

    private static Expense CreateExpense(
        string description = "Lunch",
        decimal amount = 20m,
        string category = "Food",
        DateOnly? date = null)
    {
        return new Expense
        {
            Description = description,
            Amount = amount,
            Category = category,
            Date = date ?? new DateOnly(2026, 8, 6),
            CreatedAt = new DateTime(
                2026,
                8,
                6,
                0,
                0,
                0,
                DateTimeKind.Utc),
            UpdatedAt = new DateTime(
                2026,
                8,
                6,
                0,
                0,
                0,
                DateTimeKind.Utc)
        };
    }

}
#endregion