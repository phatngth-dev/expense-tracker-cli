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

#region JsonExpenseRepositoryValidation.Budgets.Spec
public sealed partial class JsonExpenseRepositoryValidationSpec
{
    [Theory]
    [InlineData(0, 8)]
    [InlineData(2026, 0)]
    [InlineData(2026, 13)]
    public async Task FindBudgetAsync_WithInvalidKey_ReturnsValidationError(
        int year,
        int month)
    {
        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath))
            .FindBudgetAsync(year, month);

        result.IsError.Should().BeTrue();
    }

    [Fact]
    public async Task SetBudgetAsync_WithNullBudget_ReturnsBudgetRequired()
    {
        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath))
            .SetBudgetAsync(null!);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("budget.required");
    }

    [Theory]
    [InlineData(0, 8, 100)]
    [InlineData(2026, 0, 100)]
    [InlineData(2026, 13, 100)]
    [InlineData(2026, 8, 0)]
    public async Task SetBudgetAsync_WithInvalidValues_ReturnsValidationError(
        int year,
        int month,
        decimal amount)
    {
        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath))
            .SetBudgetAsync(new Budget
            {
                Year = year,
                Month = month,
                Amount = amount
            });

        result.IsError.Should().BeTrue();
    }

    [Fact]
    public async Task SetBudgetAsync_WithDefaultTimestamps_FillsThem()
    {
        var repository = new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath));

        var result = await repository.SetBudgetAsync(new Budget
        {
            Year = 2026,
            Month = 8,
            Amount = 100m
        });

        result.IsError.Should().BeFalse();
        result.Value.CreatedAt.Should().NotBe(default);
        result.Value.UpdatedAt.Should().Be(result.Value.CreatedAt);
    }

    [Theory]
    [InlineData(0, 8)]
    [InlineData(2026, 0)]
    [InlineData(2026, 13)]
    public async Task DeleteBudgetAsync_WithInvalidKey_ReturnsValidationError(
        int year,
        int month)
    {
        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath))
            .DeleteBudgetAsync(year, month);

        result.IsError.Should().BeTrue();
    }

    [Fact]
    public async Task AddAsync_WithExistingBudget_LoadsAndUpdatesBudget()
    {
        var repository = new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath));

        await repository.SetBudgetAsync(new Budget
        {
            Year = 2026,
            Month = 8,
            Amount = 100m
        });

        var reloaded = new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath));

        await reloaded.SetBudgetAsync(new Budget
        {
            Year = 2026,
            Month = 8,
            Amount = 200m
        });

        var budgets = await reloaded.GetBudgetsAsync();

        budgets.Value.Should().ContainSingle()
            .Which.Amount.Should().Be(200m);
    }

    [Fact]
    public async Task GetBudgetsAsync_OrdersByYearAndMonth()
    {
        var repository = new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath));

        await repository.SetBudgetAsync(new Budget { Year = 2026, Month = 9, Amount = 1m });
        await repository.SetBudgetAsync(new Budget { Year = 2025, Month = 12, Amount = 2m });
        await repository.SetBudgetAsync(new Budget { Year = 2026, Month = 1, Amount = 3m });

        var result = await repository.GetBudgetsAsync();

        result.Value.Select(budget => (budget.Year, budget.Month))
            .Should().ContainInOrder((2025, 12), (2026, 1), (2026, 9));
    }
}
#endregion