using AwesomeAssertions;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Unit.Tests.Fakes;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace ExpenseTracker.Unit.Tests.Features.Expenses;

#region ListExpenses.Spec
[Trait("Category", "Handlers")]
[Trait("Layer", "Application")]
public sealed class ListExpensesSpec
{
    private static readonly DateTimeOffset Now =
        new(2026, 8, 6, 12, 0, 0, TimeSpan.Zero);

    private static TestTimeProvider TimeProvider => new(Now);
    private readonly InMemoryExpenseRepository _repository = new();

    private ListExpenses.Handler CreateHandler()
    {
        return new ListExpenses.Handler(
            _repository,
            NullLogger<ListExpenses.Handler>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WithNoExpenses_ReturnsEmptyList()
    {
        var result = await CreateHandler().HandleAsync(
            new ListExpenses.Request(ExpenseFilter.All));

        result.IsError.Should().BeFalse();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task HandleAsync_WithNoFilter_ReturnsEveryExpenseSortedByDate()
    {
        await SeedAsync();

        var result = await CreateHandler().HandleAsync(
            new ListExpenses.Request(ExpenseFilter.All));

        result.IsError.Should().BeFalse();
        result.Value.Should().HaveCount(4);
        result.Value.Select(expense => expense.Description)
            .Should().ContainInOrder(
                "January lunch",
                "February lunch",
                "February dinner",
                "December lunch");
    }

    [Theory]
    [InlineData(2, null, null, 2)]
    [InlineData(null, 2025, null, 3)]
    [InlineData(null, 2026, null, 1)]
    [InlineData(null, null, "food", 3)]
    [InlineData(2, 2025, "food", 1)]
    [InlineData(2, 2025, "travel", 1)]
    public async Task HandleAsync_WithFilter_ReturnsMatchingExpenses(
        int? month,
        int? year,
        string? category,
        int expectedCount)
    {
        await SeedAsync();

        var result = await CreateHandler().HandleAsync(
            new ListExpenses.Request(
                new ExpenseFilter(month, year, category)));

        result.IsError.Should().BeFalse();
        result.Value.Should().HaveCount(expectedCount);
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(13, null)]
    [InlineData(null, 0)]
    [InlineData(null, 10000)]
    public async Task HandleAsync_WithInvalidFilter_ReturnsValidationError(
        int? month,
        int? year)
    {
        var result = await CreateHandler().HandleAsync(
            new ListExpenses.Request(
                new ExpenseFilter(month, year)));

        result.IsError.Should().BeTrue();
    }

    private async Task SeedAsync()
    {
        await AddAsync(
            "January lunch",
            10m,
            "food",
            new DateOnly(2025, 1, 15));

        await AddAsync(
            "February lunch",
            20m,
            "food",
            new DateOnly(2025, 2, 10));

        await AddAsync(
            "February dinner",
            30m,
            "travel",
            new DateOnly(2025, 2, 20));

        await AddAsync(
            "December lunch",
            40m,
            "food",
            new DateOnly(2026, 12, 1));
    }

    private Task AddAsync(
        string description,
        decimal amount,
        string category,
        DateOnly date)
    {
        return _repository.AddAsync(new Expense
        {
            Description = description,
            Amount = amount,
            Category = category,
            Date = date
        });
    }

    [Fact]
    public async Task List_WhenRepositoryFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository { FailGetAll = true };
        var handler = new ListExpenses.Handler(
            repository,
            NullLogger<ListExpenses.Handler>.Instance);

        var result = await handler.HandleAsync(
            new ListExpenses.Request(ExpenseFilter.All));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }

    [Fact]
    public void List_WithNullRequest_ReturnsRequestRequired()
    {
        var handler = new ListExpenses.Handler(
            new InMemoryExpenseRepository(),
            NullLogger<ListExpenses.Handler>.Instance);

        var result = ListExpenses.Handler.ValidateRequest(null!);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("request.required");
    }
}
#endregion