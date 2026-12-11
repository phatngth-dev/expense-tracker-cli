using AwesomeAssertions;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Features.Exports;
using ExpenseTracker.Unit.Tests.Fakes;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace ExpenseTracker.Unit.Tests.Features.Exports;

#region ExportExpenses.Spec
[Trait("Category", "Handlers")]
[Trait("Layer", "Application")]
public sealed class ExportExpensesSpec
{
    private static readonly DateTimeOffset Now =
        new(2026, 8, 6, 12, 0, 0, TimeSpan.Zero);

    private static TestTimeProvider TimeProvider => new(Now);
    private readonly InMemoryExpenseRepository _repository = new();

    private ExportExpenses.Handler CreateHandler()
    {
        return new ExportExpenses.Handler(
            _repository,
            NullLogger<ExportExpenses.Handler>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WithNoExpenses_ReturnsHeaderOnly()
    {
        var result = await CreateHandler().HandleAsync(
            new ExportExpenses.Request(ExpenseFilter.All));

        result.IsError.Should().BeFalse();
        result.Value.Count.Should().Be(0);
        result.Value.Content.TrimEnd().Should()
            .Be("Id,Date,Description,Amount,Category");
    }

    [Fact]
    public async Task HandleAsync_WithExpenses_WritesCsvRows()
    {
        await _repository.AddAsync(new Expense
        {
            Description = "Lunch",
            Amount = 20m,
            Category = "Food",
            Date = new DateOnly(2026, 8, 6)
        });

        var result = await CreateHandler().HandleAsync(
            new ExportExpenses.Request(ExpenseFilter.All));

        result.IsError.Should().BeFalse();
        result.Value.Count.Should().Be(1);
        result.Value.Content.Should().Contain(
            "1,2026-08-06,Lunch,20.00,Food");
    }

    [Fact]
    public async Task HandleAsync_EscapesCommasAndQuotes()
    {
        await _repository.AddAsync(new Expense
        {
            Description = "Lunch, \"special\"",
            Amount = 20m,
            Category = "Food",
            Date = new DateOnly(2026, 8, 6)
        });

        var result = await CreateHandler().HandleAsync(
            new ExportExpenses.Request(ExpenseFilter.All));

        result.IsError.Should().BeFalse();
        result.Value.Content.Should().Contain(
            "\"Lunch, \"\"special\"\"\"");
    }

    [Fact]
    public async Task HandleAsync_WithFilter_ExportsMatchingExpenses()
    {
        await _repository.AddAsync(new Expense
        {
            Description = "Lunch",
            Amount = 20m,
            Category = "Food",
            Date = new DateOnly(2026, 8, 6)
        });

        await _repository.AddAsync(new Expense
        {
            Description = "Train",
            Amount = 10m,
            Category = "Travel",
            Date = new DateOnly(2026, 8, 7)
        });

        var result = await CreateHandler().HandleAsync(
            new ExportExpenses.Request(
                new ExpenseFilter(null, null, "travel")));

        result.IsError.Should().BeFalse();
        result.Value.Count.Should().Be(1);
        result.Value.Content.Should().Contain("Train");
        result.Value.Content.Should().NotContain("Lunch");
    }

    [Fact]
    public async Task Export_WhenGetAllFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository { FailGetAll = true };
        var handler = new ExportExpenses.Handler(
            repository,
            NullLogger<ExportExpenses.Handler>.Instance);

        var result = await handler.HandleAsync(
            new ExportExpenses.Request(ExpenseFilter.All));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }
}
#endregion