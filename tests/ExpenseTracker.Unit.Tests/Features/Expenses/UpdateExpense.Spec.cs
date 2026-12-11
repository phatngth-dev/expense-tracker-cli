using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Unit.Tests.Fakes;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace ExpenseTracker.Unit.Tests.Features.Expenses;

#region UpdateExpense.Spec
[Trait("Category", "Handlers")]
[Trait("Layer", "Application")]
public sealed class UpdateExpenseSpec
{
    private static readonly DateTimeOffset Now =
        new(2026, 8, 6, 12, 0, 0, TimeSpan.Zero);

    private static TestTimeProvider TimeProvider => new(Now);
    private static readonly DateTimeOffset Created =
        new(2026, 1, 1, 8, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset Updated =
        new(2026, 1, 2, 9, 30, 0, TimeSpan.Zero);

    private readonly InMemoryExpenseRepository _repository = new();
    private readonly TestTimeProvider _timeProvider = new(Updated);

    private UpdateExpense.Handler CreateHandler()
    {
        return new UpdateExpense.Handler(
            _repository,
            NullLogger<UpdateExpense.Handler>.Instance,
            _timeProvider);
    }

    private async Task<Expense> SeedExpenseAsync()
    {
        var result = await _repository.AddAsync(new Expense
        {
            Description = "Lunch",
            Amount = 20m,
            Category = "Food",
            Date = new DateOnly(2026, 1, 1),
            CreatedAt = Created.UtcDateTime,
            UpdatedAt = Created.UtcDateTime
        });

        return result.Value;
    }

    [Fact]
    public async Task HandleAsync_WithAllFields_UpdatesExpense()
    {
        var expense = await SeedExpenseAsync();

        var result = await CreateHandler().HandleAsync(
            new UpdateExpense.Request(
                expense.Id,
                "  Dinner  ",
                35.50m,
                "  Dining  ",
                new DateOnly(2026, 2, 2)));

        result.IsError.Should().BeFalse();
        result.Value.Description.Should().Be("Dinner");
        result.Value.Amount.Should().Be(35.50m);
        result.Value.Category.Should().Be("Dining");
        result.Value.Date.Should().Be(new DateOnly(2026, 2, 2));
        result.Value.CreatedAt.Should().Be(Created.UtcDateTime);
        result.Value.UpdatedAt.Should().Be(Updated.UtcDateTime);

        var persisted = await _repository.GetByIdAsync(expense.Id);
        persisted.Value.Description.Should().Be("Dinner");
    }

    [Fact]
    public async Task HandleAsync_WithSingleField_LeavesOtherFieldsUntouched()
    {
        var expense = await SeedExpenseAsync();

        var result = await CreateHandler().HandleAsync(
            new UpdateExpense.Request(
                expense.Id,
                null,
                25m,
                null,
                null));

        result.IsError.Should().BeFalse();
        result.Value.Description.Should().Be("Lunch");
        result.Value.Amount.Should().Be(25m);
        result.Value.Category.Should().Be("Food");
        result.Value.Date.Should().Be(new DateOnly(2026, 1, 1));
    }

    [Fact]
    public async Task HandleAsync_WithUnknownExpense_ReturnsNotFound()
    {
        var result = await CreateHandler().HandleAsync(
            new UpdateExpense.Request(
                999,
                "Dinner",
                25m,
                null,
                null));

        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidId_ReturnsIdError()
    {
        var result = await CreateHandler().HandleAsync(
            new UpdateExpense.Request(
                0,
                "Dinner",
                null,
                null,
                null));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.id.invalid");
    }

    [Fact]
    public async Task HandleAsync_WithNoFields_ReturnsValidationError()
    {
        var expense = await SeedExpenseAsync();

        var result = await CreateHandler().HandleAsync(
            new UpdateExpense.Request(
                expense.Id,
                null,
                null,
                null,
                null));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.update.empty");
    }

    [Fact]
    public async Task HandleAsync_WithEmptyDescription_ReturnsRequiredError()
    {
        var expense = await SeedExpenseAsync();

        var result = await CreateHandler().HandleAsync(
            new UpdateExpense.Request(
                expense.Id,
                "   ",
                null,
                null,
                null));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should()
            .Be("expense.description.empty");
    }

    [Fact]
    public async Task HandleAsync_WithNegativeAmount_ReturnsPositiveError()
    {
        var expense = await SeedExpenseAsync();

        var result = await CreateHandler().HandleAsync(
            new UpdateExpense.Request(
                expense.Id,
                null,
                -1m,
                null,
                null));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should()
            .Be("expense.amount.positive");
    }

    [Fact]
    public async Task HandleAsync_WithEmptyCategory_ResetsToGeneral()
    {
        var expense = await SeedExpenseAsync();

        var result = await CreateHandler().HandleAsync(
            new UpdateExpense.Request(
                expense.Id,
                null,
                null,
                "   ",
                null));

        result.IsError.Should().BeFalse();
        result.Value.Category.Should().Be("general");
    }

    [Fact]
    public async Task Update_WhenGetByIdFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository { FailGetById = true };
        var handler = new UpdateExpense.Handler(
            repository,
            NullLogger<UpdateExpense.Handler>.Instance,
            TimeProvider);

        var result = await handler.HandleAsync(
            new UpdateExpense.Request(1, "Dinner", 20m, null, null));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }

    [Fact]
    public async Task Update_WhenUpdateFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository();
        var seeded = await repository.AddAsync(new Expense
        {
            Description = "Lunch",
            Amount = 20m,
            Category = "Food",
            Date = new DateOnly(2026, 8, 6)
        });
        repository.FailUpdate = true;

        var handler = new UpdateExpense.Handler(
            repository,
            NullLogger<UpdateExpense.Handler>.Instance,
            TimeProvider);

        var result = await handler.HandleAsync(
            new UpdateExpense.Request(seeded.Value.Id, "Dinner", 20m, null, null));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }

    [Fact]
    public async Task Update_WhenGetByIdSucceeds_AppliesChanges()
    {
        var repository = new FailingExpenseRepository();
        var seeded = await repository.AddAsync(new Expense
        {
            Description = "Lunch",
            Amount = 20m,
            Category = "Food",
            Date = new DateOnly(2026, 8, 6)
        });

        var handler = new UpdateExpense.Handler(
            repository,
            NullLogger<UpdateExpense.Handler>.Instance,
            TimeProvider);

        var result = await handler.HandleAsync(
            new UpdateExpense.Request(seeded.Value.Id, "Dinner", 30m, "Dining", null));

        result.IsError.Should().BeFalse();
        result.Value.Description.Should().Be("Dinner");
        result.Value.Amount.Should().Be(30m);
        result.Value.Category.Should().Be("Dining");
    }
}
#endregion