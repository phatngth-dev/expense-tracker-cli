using AwesomeAssertions;

using ExpenseTracker.Application.Features.Budgets;
using ExpenseTracker.Unit.Tests.Fakes;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Features.Budgets;

#region SetBudget.Spec
[Trait("Category", "Handlers")]
[Trait("Layer", "Application")]
public sealed class SetBudgetSpec
{
    private static readonly DateTimeOffset Now =
        new(2026, 8, 6, 12, 0, 0, TimeSpan.Zero);

    private static TestTimeProvider TimeProvider => new(Now);
    private readonly InMemoryExpenseRepository _repository = new();
    private readonly TestTimeProvider _timeProvider = new(Now);

    private SetBudget.Handler CreateSetHandler()
    {
        return new SetBudget.Handler(
            _repository,
            NullLogger<SetBudget.Handler>.Instance,
            _timeProvider);
    }

    [Fact]
    public async Task Set_WithValidRequest_PersistsBudget()
    {
        var result = await CreateSetHandler().HandleAsync(
            new SetBudget.Request(null, 8, 500m));

        result.IsError.Should().BeFalse();
        result.Value.Year.Should().Be(2026);
        result.Value.Month.Should().Be(8);
        result.Value.Amount.Should().Be(500m);
        _repository.Budgets.Should().ContainSingle();
    }

    [Fact]
    public async Task Set_WithExplicitYear_UsesSuppliedYear()
    {
        var result = await CreateSetHandler().HandleAsync(
            new SetBudget.Request(2025, 12, 100m));

        result.IsError.Should().BeFalse();
        result.Value.Year.Should().Be(2025);
    }

    [Fact]
    public async Task Set_AgainForSameMonth_ReplacesExistingBudget()
    {
        var handler = CreateSetHandler();

        await handler.HandleAsync(new SetBudget.Request(2026, 8, 500m));
        var result = await handler.HandleAsync(
            new SetBudget.Request(2026, 8, 600m));

        result.IsError.Should().BeFalse();
        _repository.Budgets.Should().ContainSingle()
            .Which.Amount.Should().Be(600m);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public async Task Set_WithInvalidMonth_ReturnsValidationError(int month)
    {
        var result = await CreateSetHandler().HandleAsync(
            new SetBudget.Request(2026, month, 500m));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.month.invalid");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Set_WithInvalidAmount_ReturnsValidationError(
        decimal amount)
    {
        var result = await CreateSetHandler().HandleAsync(
            new SetBudget.Request(2026, 8, amount));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("budget.amount.positive");
    }

    [Fact]
    public async Task SetBudget_WhenRepositoryFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository { FailSetBudget = true };
        var handler = new SetBudget.Handler(
            repository,
            NullLogger<SetBudget.Handler>.Instance,
            TimeProvider);

        var result = await handler.HandleAsync(
            new SetBudget.Request(2026, 8, 500m));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }

    [Fact]
    public async Task SetBudget_WithNullRequest_ReturnsRequestRequired()
    {
        var handler = new SetBudget.Handler(
            new InMemoryExpenseRepository(),
            NullLogger<SetBudget.Handler>.Instance,
            TimeProvider);

        var result = await handler.HandleAsync(null!);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("request.required");
    }
}
#endregion