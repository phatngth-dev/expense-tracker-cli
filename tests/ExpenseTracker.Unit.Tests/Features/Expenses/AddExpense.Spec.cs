using AwesomeAssertions;

using ExpenseTracker.Application.Common.Messages;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Unit.Tests.Fakes;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace ExpenseTracker.Unit.Tests.Features.Expenses;

#region AddExpense.Spec
[Trait("Category", "Handlers")]
[Trait("Layer", "Application")]
public sealed class AddExpenseSpec
{
    private static readonly DateTimeOffset Now =
        new(2026, 8, 6, 12, 0, 0, TimeSpan.Zero);

    private static TestTimeProvider TimeProvider => new(Now);

    private readonly InMemoryExpenseRepository _repository = new();
    private readonly TestTimeProvider _timeProvider = new(Now);

    private AddExpense.Handler CreateHandler()
    {
        return new AddExpense.Handler(
            _repository,
            NullLogger<AddExpense.Handler>.Instance,
            _timeProvider);
    }

    [Fact]
    public async Task HandleAsync_WithValidRequest_CreatesAndPersistsExpense()
    {
        var result = await CreateHandler().HandleAsync(
            new AddExpense.Request
            {
                Description = "  Lunch  ",
                Amount = 20m,
                Category = "  Food  "
            });

        result.IsError.Should().BeFalse();

        var expense = result.Value;
        expense.Id.Should().Be(1);
        expense.Description.Should().Be("Lunch");
        expense.Amount.Should().Be(20m);
        expense.Category.Should().Be("Food");
        expense.Date.Should().Be(new DateOnly(2026, 8, 6));
        expense.CreatedAt.Should().Be(Now.UtcDateTime);
        expense.UpdatedAt.Should().Be(Now.UtcDateTime);

        _repository.Items.Should().ContainSingle()
            .Which.Id.Should().Be(1);
    }

    [Fact]
    public async Task HandleAsync_WithoutCategory_DefaultsToGeneral()
    {
        var result = await CreateHandler().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 20m
            });

        result.IsError.Should().BeFalse();
        result.Value.Category.Should()
            .Be(ExpenseConstraints.DefaultCategory);
    }

    [Fact]
    public async Task HandleAsync_WithExplicitDate_UsesSuppliedDate()
    {
        var result = await CreateHandler().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 20m,
                Date = new DateOnly(2024, 8, 6)
            });

        result.IsError.Should().BeFalse();
        result.Value.Date.Should().Be(new DateOnly(2024, 8, 6));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task HandleAsync_WithMissingDescription_ReturnsRequiredError(
        string description)
    {
        var result = await CreateHandler().HandleAsync(
            new AddExpense.Request
            {
                Description = description,
                Amount = 20m
            });

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should()
            .Be("expense.description.empty");
        _repository.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task HandleAsync_WithZeroAmount_ReturnsPositiveError()
    {
        var result = await CreateHandler().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 0m
            });

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should()
            .Be("expense.amount.positive");
    }

    [Fact]
    public async Task HandleAsync_WithNegativeAmount_ReturnsPositiveError()
    {
        var result = await CreateHandler().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = -5m
            });

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should()
            .Be("expense.amount.positive");
    }

    [Fact]
    public async Task HandleAsync_WithTooManyDecimalPlaces_ReturnsPrecisionError()
    {
        var result = await CreateHandler().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 20.005m
            });

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should()
            .Be("expense.amount.precision");
    }

    [Fact]
    public async Task HandleAsync_WithTooLongDescription_ReturnsLengthError()
    {
        var result = await CreateHandler().HandleAsync(
            new AddExpense.Request
            {
                Description = new string(
                    'd',
                    ExpenseConstraints.Description.Max + 1),
                Amount = 20m
            });

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should()
            .Be("expense.description.length");
    }

    [Fact]
    public async Task HandleAsync_WithTooLongCategory_ReturnsLengthError()
    {
        var result = await CreateHandler().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 20m,
                Category = new string(
                    'c',
                    ExpenseConstraints.Category.Max + 1)
            });

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should()
            .Be("expense.category.length");
    }

    [Fact]
    public void ValidateRequest_WithValidRequest_ReturnsSuccess()
    {
        var result = AddExpense.Handler.ValidateRequest(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 20m
            });

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public async Task Add_WhenRepositoryFails_ReturnsRepositoryError()
    {
        var repository = new FailingExpenseRepository { FailAdd = true };
        var handler = new AddExpense.Handler(
            repository,
            NullLogger<AddExpense.Handler>.Instance,
            TimeProvider);

        var result = await handler.HandleAsync(new AddExpense.Request
        {
            Description = "Lunch",
            Amount = 20m
        });

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("test.repository.failure");
    }

    [Fact]
    public async Task Add_WithNullRequest_ReturnsRequestRequired()
    {
        var handler = new AddExpense.Handler(
            new InMemoryExpenseRepository(),
            NullLogger<AddExpense.Handler>.Instance,
            TimeProvider);

        var result = await handler.HandleAsync(null!);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("request.required");
    }
}
#endregion