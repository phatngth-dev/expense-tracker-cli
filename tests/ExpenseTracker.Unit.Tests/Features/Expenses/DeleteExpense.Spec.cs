using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Unit.Tests.Fakes;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace ExpenseTracker.Unit.Tests.Features.Expenses;

#region DeleteExpense.Spec
[Trait("Category", "Handlers")]
[Trait("Layer", "Application")]
public sealed class DeleteExpenseSpec
{
    private static readonly DateTimeOffset Now =
        new(2026, 8, 6, 12, 0, 0, TimeSpan.Zero);

    private static TestTimeProvider TimeProvider => new(Now);
    private readonly InMemoryExpenseRepository _repository = new();

    private DeleteExpense.Handler CreateHandler()
    {
        return new DeleteExpense.Handler(
            _repository,
            NullLogger<DeleteExpense.Handler>.Instance);
    }

    private async Task<Expense> SeedExpenseAsync()
    {
        var result = await _repository.AddAsync(new Expense
        {
            Description = "Lunch",
            Amount = 20m
        });

        return result.Value;
    }

    [Fact]
    public async Task HandleAsync_WithExistingExpense_DeletesExpense()
    {
        var expense = await SeedExpenseAsync();

        var result = await CreateHandler().HandleAsync(
            new DeleteExpense.Request(expense.Id));

        result.IsError.Should().BeFalse();
        _repository.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task HandleAsync_WithUnknownExpense_ReturnsNotFound()
    {
        var result = await CreateHandler().HandleAsync(
            new DeleteExpense.Request(999));

        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidId_ReturnsIdError()
    {
        var result = await CreateHandler().HandleAsync(
            new DeleteExpense.Request(0));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.id.invalid");
    }

    [Fact]
    public async Task HandleAsync_DeletingTwice_ReturnsNotFoundSecondTime()
    {
        var expense = await SeedExpenseAsync();
        var handler = CreateHandler();

        var first = await handler.HandleAsync(
            new DeleteExpense.Request(expense.Id));

        var second = await handler.HandleAsync(
            new DeleteExpense.Request(expense.Id));

        first.IsError.Should().BeFalse();
        second.IsError.Should().BeTrue();
        second.FirstError.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Delete_WhenGetByIdFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository { FailGetById = true };
        var handler = new DeleteExpense.Handler(
            repository,
            NullLogger<DeleteExpense.Handler>.Instance);

        var result = await handler.HandleAsync(new DeleteExpense.Request(1));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }

    [Fact]
    public async Task Delete_WhenDeleteFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository();
        var seeded = await repository.AddAsync(new Expense
        {
            Description = "Lunch",
            Amount = 20m,
            Category = "Food",
            Date = new DateOnly(2026, 8, 6)
        });
        repository.FailDelete = true;

        var handler = new DeleteExpense.Handler(
            repository,
            NullLogger<DeleteExpense.Handler>.Instance);

        var result = await handler.HandleAsync(
            new DeleteExpense.Request(seeded.Value.Id));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }
}
#endregion