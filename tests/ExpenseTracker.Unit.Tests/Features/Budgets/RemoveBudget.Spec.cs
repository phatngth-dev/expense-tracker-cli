using AwesomeAssertions;

using ExpenseTracker.Application.Features.Budgets;
using ExpenseTracker.Unit.Tests.Fakes;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Features.Budgets;

#region RemoveBudget.Spec
[Trait("Category", "Handlers")]
[Trait("Layer", "Application")]
public sealed class RemoveBudgetSpec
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

    private RemoveBudget.Handler CreateRemoveHandler()
    {
        return new RemoveBudget.Handler(
            _repository,
            NullLogger<RemoveBudget.Handler>.Instance,
            _timeProvider);
    }

    [Fact]
    public async Task Remove_WithExistingBudget_DeletesBudget()
    {
        await CreateSetHandler().HandleAsync(
            new SetBudget.Request(2026, 8, 500m));

        var result = await CreateRemoveHandler().HandleAsync(
            new RemoveBudget.Request(2026, 8));

        result.IsError.Should().BeFalse();
        _repository.Budgets.Should().BeEmpty();
    }

    [Fact]
    public async Task Remove_WithMissingBudget_ReturnsNotFound()
    {
        var result = await CreateRemoveHandler().HandleAsync(
            new RemoveBudget.Request(2026, 8));

        result.IsError.Should().BeTrue();
    }

    [Fact]
    public async Task RemoveBudget_WhenRepositoryFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository { FailDeleteBudget = true };
        var handler = new RemoveBudget.Handler(
            repository,
            NullLogger<RemoveBudget.Handler>.Instance,
            TimeProvider);

        var result = await handler.HandleAsync(
            new RemoveBudget.Request(2026, 8));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }

    [Fact]
    public async Task RemoveBudget_WithNullRequest_ReturnsRequestRequired()
    {
        var handler = new RemoveBudget.Handler(
            new InMemoryExpenseRepository(),
            NullLogger<RemoveBudget.Handler>.Instance,
            TimeProvider);

        var result = await handler.HandleAsync(null!);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("request.required");
    }
}
#endregion