using AwesomeAssertions;

using ExpenseTracker.Application.Features.Budgets;
using ExpenseTracker.Unit.Tests.Fakes;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Features.Budgets;

#region ListBudgets.Spec
[Trait("Category", "Handlers")]
[Trait("Layer", "Application")]
public sealed class ListBudgetsSpec
{
    private static readonly DateTimeOffset Now =
        new(2026, 8, 6, 12, 0, 0, TimeSpan.Zero);

    private static TestTimeProvider TimeProvider => new(Now);
    private readonly InMemoryExpenseRepository _repository = new();
    private readonly TestTimeProvider _timeProvider = new(Now);

    [Fact]
    public async Task ListBudgets_WhenRepositoryFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository { FailGetBudgets = true };
        var handler = new ListBudgets.Handler(repository);

        var result = await handler.HandleAsync();

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }
}
#endregion