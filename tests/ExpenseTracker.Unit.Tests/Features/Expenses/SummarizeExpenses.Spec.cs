using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Features.Budgets;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Unit.Tests.Fakes;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace ExpenseTracker.Unit.Tests.Features.Expenses;

#region SummarizeExpenses.Spec
[Trait("Category", "Handlers")]
[Trait("Layer", "Application")]
public sealed class SummarizeExpensesSpec
{
    private static readonly DateTimeOffset Now =
        new(2026, 8, 6, 12, 0, 0, TimeSpan.Zero);

    private static TestTimeProvider TimeProvider => new(Now);

    private readonly InMemoryExpenseRepository _repository = new();
    private readonly TestTimeProvider _timeProvider = new(Now);

    private SummarizeExpenses.Handler CreateHandler()
    {
        return new SummarizeExpenses.Handler(
            _repository, _repository,
            NullLogger<SummarizeExpenses.Handler>.Instance,
            _timeProvider);
    }

    [Fact]
    public async Task HandleAsync_WithoutFilters_SummarisesAllExpenses()
    {
        await SeedAsync();

        var result = await CreateHandler().HandleAsync(
            new SummarizeExpenses.Request(null, null));

        result.IsError.Should().BeFalse();
        result.Value.Total.Should().Be(75m);
        result.Value.Count.Should().Be(4);
        result.Value.Month.Should().BeNull();
        result.Value.Year.Should().BeNull();
        result.Value.ByCategory.Should().HaveCount(2);
        result.Value.ByCategory[0].Total.Should().Be(50m);
    }

    [Fact]
    public async Task HandleAsync_WithMonth_DefaultsToCurrentYear()
    {
        await SeedAsync();

        var result = await CreateHandler().HandleAsync(
            new SummarizeExpenses.Request(8, null));

        result.IsError.Should().BeFalse();
        result.Value.Total.Should().Be(45m);
        result.Value.Count.Should().Be(2);
        result.Value.Month.Should().Be(8);
        result.Value.Year.Should().Be(2026);
    }

    [Fact]
    public async Task HandleAsync_WithMonthAndYear_UsesSuppliedYear()
    {
        await SeedAsync();

        var result = await CreateHandler().HandleAsync(
            new SummarizeExpenses.Request(8, 2025));

        result.IsError.Should().BeFalse();
        result.Value.Total.Should().Be(30m);
        result.Value.Year.Should().Be(2025);
    }

    [Fact]
    public async Task HandleAsync_WithYearOnly_SummarisesWholeYear()
    {
        await SeedAsync();

        var result = await CreateHandler().HandleAsync(
            new SummarizeExpenses.Request(null, 2025));

        result.IsError.Should().BeFalse();
        result.Value.Total.Should().Be(30m);
        result.Value.Year.Should().Be(2025);
    }

    [Fact]
    public async Task HandleAsync_WithBudgetNotExceeded_ReportsRemaining()
    {
        await SeedAsync();

        await _repository.SetBudgetAsync(new Budget
        {
            Year = 2026,
            Month = 8,
            Amount = 100m
        });

        var result = await CreateHandler().HandleAsync(
            new SummarizeExpenses.Request(8, null));

        result.IsError.Should().BeFalse();
        result.Value.Budget.Should().NotBeNull();
        result.Value.BudgetExceeded.Should().BeFalse();
        result.Value.Remaining.Should().Be(55m);
    }

    [Fact]
    public async Task HandleAsync_WithBudgetExceeded_FlagsWarning()
    {
        await SeedAsync();

        await _repository.SetBudgetAsync(new Budget
        {
            Year = 2026,
            Month = 8,
            Amount = 20m
        });

        var result = await CreateHandler().HandleAsync(
            new SummarizeExpenses.Request(8, null));

        result.IsError.Should().BeFalse();
        result.Value.BudgetExceeded.Should().BeTrue();
        result.Value.Remaining.Should().Be(-25m);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidMonth_ReturnsValidationError()
    {
        var result = await CreateHandler().HandleAsync(
            new SummarizeExpenses.Request(13, null));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.month.invalid");
    }

    private async Task SeedAsync()
    {
        await AddAsync(10m, "food", new DateOnly(2025, 8, 1));
        await AddAsync(20m, "travel", new DateOnly(2025, 8, 2));
        await AddAsync(15m, "food", new DateOnly(2026, 8, 3));
        await AddAsync(30m, "travel", new DateOnly(2026, 8, 4));
    }

    private Task AddAsync(
        decimal amount,
        string category,
        DateOnly date)
    {
        return _repository.AddAsync(new Expense
        {
            Description = "Expense",
            Amount = amount,
            Category = category,
            Date = date
        });
    }

    [Fact]
    public async Task Summary_WhenGetAllFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository { FailGetAll = true };
        var handler = new SummarizeExpenses.Handler(
            repository, repository,
            NullLogger<SummarizeExpenses.Handler>.Instance,
            TimeProvider);

        var result = await handler.HandleAsync(
            new SummarizeExpenses.Request(null, null));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }

    [Fact]
    public async Task Summary_WhenFindBudgetFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository();
        await repository.AddAsync(new Expense
        {
            Description = "Lunch",
            Amount = 20m,
            Category = "Food",
            Date = new DateOnly(2026, 8, 6)
        });
        repository.FailFindBudget = true;

        var handler = new SummarizeExpenses.Handler(
            repository, repository,
            NullLogger<SummarizeExpenses.Handler>.Instance,
            TimeProvider);

        var result = await handler.HandleAsync(
            new SummarizeExpenses.Request(8, 2026));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }
}
#endregion