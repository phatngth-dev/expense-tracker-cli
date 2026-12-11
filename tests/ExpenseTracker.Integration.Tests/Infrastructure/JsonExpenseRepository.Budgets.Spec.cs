using System.Text.Json;

using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure.Persistence;

using Xunit;

namespace ExpenseTracker.Integration.Tests.Infrastructure;

#region JsonExpenseRepository.Budgets.Spec
public sealed partial class JsonExpenseRepositorySpec
{
    [Fact]
    public async Task Budgets_CanBeSetFoundUpdatedListedAndDeleted()
    {
        var repository = CreateRepository();

        await repository.SetBudgetAsync(new Budget
        {
            Year = 2026,
            Month = 8,
            Amount = 500m
        });

        var found = await repository.FindBudgetAsync(2026, 8);
        found.IsError.Should().BeFalse();
        found.Value.Should().NotBeNull();
        found.Value!.Amount.Should().Be(500m);

        await repository.SetBudgetAsync(new Budget
        {
            Year = 2026,
            Month = 8,
            Amount = 600m
        });

        var budgets = await repository.GetBudgetsAsync();
        budgets.Value.Should().ContainSingle()
            .Which.Amount.Should().Be(600m);

        var deleted = await repository.DeleteBudgetAsync(2026, 8);

        deleted.IsError.Should().BeFalse();
        (await repository.GetBudgetsAsync()).Value.Should().BeEmpty();
        (await repository.FindBudgetAsync(2026, 8)).Value.Should().BeNull();
    }

    [Fact]
    public async Task DeleteBudgetAsync_WithMissingBudget_ReturnsNotFound()
    {
        var result = await CreateRepository().DeleteBudgetAsync(2026, 8);

        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.NotFound);
    }
}
#endregion