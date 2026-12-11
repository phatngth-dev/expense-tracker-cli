using System.Text.Json;

using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Common.Errors;
using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure.Configuration;
using ExpenseTracker.Application.Infrastructure.Persistence;
using ExpenseTracker.Integration.Tests.Fakes;

using Microsoft.Extensions.Configuration;

using Xunit;

namespace ExpenseTracker.Integration.Tests.Infrastructure;

#region JsonExpenseRepositoryValidation.Expenses.Spec
public sealed partial class JsonExpenseRepositoryValidationSpec
{
    [Fact]
    public async Task AddAsync_WithNullExpense_ReturnsExpenseRequired()
    {
        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath))
            .AddAsync(null!);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.required");
    }

    [Fact]
    public async Task AddAsync_WithEmptyDescription_ReturnsDescriptionRequired()
    {
        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath))
            .AddAsync(new Expense { Description = " ", Amount = 20m });

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.description.empty");
    }

    [Fact]
    public async Task AddAsync_WithInvalidAmount_ReturnsAmountInvalid()
    {
        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath))
            .AddAsync(new Expense { Description = "Lunch", Amount = 0m });

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.amount.invalid");
    }

    [Fact]
    public async Task AddAsync_FillsDefaultDateTimestampsAndCategory()
    {
        var repository = new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath));

        var result = await repository.AddAsync(new Expense
        {
            Description = "Lunch",
            Amount = 20m,
            Category = " ",
            Date = default,
            CreatedAt = default,
            UpdatedAt = default
        });

        result.IsError.Should().BeFalse();
        result.Value.Category.Should().Be(ExpenseConstraints.DefaultCategory);
        result.Value.CreatedAt.Should().NotBe(default);
        result.Value.UpdatedAt.Should().Be(result.Value.CreatedAt);
        result.Value.Date.Should().Be(DateOnly.FromDateTime(DateTime.UtcNow));
    }

    [Fact]
    public async Task AddAsync_WithExplicitId_PreservesIdAndAdvancesNextId()
    {
        var repository = new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath));

        var explicitExpense = await repository.AddAsync(new Expense
        {
            Id = 7,
            Description = "Lunch",
            Amount = 20m,
            Date = new DateOnly(2026, 8, 6)
        });

        var autoExpense = await repository.AddAsync(new Expense
        {
            Description = "Dinner",
            Amount = 10m,
            Date = new DateOnly(2026, 8, 6)
        });

        explicitExpense.Value.Id.Should().Be(7);
        autoExpense.Value.Id.Should().Be(8);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ReturnsIdRequired()
    {
        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath))
            .GetByIdAsync(0);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.id.empty");
    }

    [Fact]
    public async Task DeleteAsync_WithInvalidId_ReturnsIdRequired()
    {
        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath)).DeleteAsync(0);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.id.empty");
    }

    [Fact]
    public async Task UpdateAsync_WithNullExpense_ReturnsExpenseRequired()
    {
        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath))
            .UpdateAsync(null!);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.required");
    }

    [Theory]
    [InlineData(0, "Lunch", 20)]
    [InlineData(1, " ", 20)]
    [InlineData(1, "Lunch", 0)]
    public async Task UpdateAsync_WithInvalidExpense_ReturnsValidationError(
        int id,
        string description,
        decimal amount)
    {
        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath))
            .UpdateAsync(new Expense
            {
                Id = id,
                Description = description,
                Amount = amount
            });

        result.IsError.Should().BeTrue();
    }

    [Fact]
    public async Task UpdateAsync_WithDefaultFields_PreservesStoredDateAndCategory()
    {
        var repository = new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath));
        var added = await repository.AddAsync(new Expense
        {
            Description = "Lunch",
            Amount = 20m,
            Category = "Food",
            Date = new DateOnly(2026, 8, 6)
        });

        var update = added.Value with
        {
            Description = "Dinner",
            Amount = 30m,
            Category = " ",
            Date = default,
            UpdatedAt = default
        };

        var result = await repository.UpdateAsync(update);

        result.IsError.Should().BeFalse();

        var reloaded = await repository.GetByIdAsync(update.Id);

        reloaded.Value.Description.Should().Be("Dinner");
        reloaded.Value.Category.Should().Be(ExpenseConstraints.DefaultCategory);
        reloaded.Value.Date.Should().Be(new DateOnly(2026, 8, 6));
        reloaded.Value.UpdatedAt.Should().NotBe(default);
    }
}
#endregion