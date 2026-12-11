using System.Text.Json;

using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure.Persistence;

using Xunit;

namespace ExpenseTracker.Integration.Tests.Infrastructure;

#region JsonExpenseRepository.Expenses.Spec
public sealed partial class JsonExpenseRepositorySpec
{
    [Fact]
    public async Task AddAsync_PersistsExpenseAndReloadsFromDisk()
    {
        var expense = CreateExpense();

        var addResult = await CreateRepository().AddAsync(expense);

        addResult.IsError.Should().BeFalse();
        addResult.Value.Id.Should().Be(1);
        File.Exists(FilePath).Should().BeTrue();

        var reloaded = CreateRepository();
        var getResult = await reloaded.GetByIdAsync(addResult.Value.Id);

        getResult.IsError.Should().BeFalse();
        getResult.Value.Description.Should().Be("Lunch");
        getResult.Value.Amount.Should().Be(20m);
        getResult.Value.Category.Should().Be("Food");
        getResult.Value.Date.Should().Be(new DateOnly(2026, 8, 6));
    }

    [Fact]
    public async Task AddAsync_AssignsIncreasingIds()
    {
        var repository = CreateRepository();

        var first = await repository.AddAsync(CreateExpense("First"));
        var second = await repository.AddAsync(CreateExpense("Second"));

        first.Value.Id.Should().Be(1);
        second.Value.Id.Should().Be(2);
    }

    [Fact]
    public async Task AddAsync_AfterDeletingHighestId_DoesNotReuseId()
    {
        var repository = CreateRepository();

        await repository.AddAsync(CreateExpense("First"));
        await repository.AddAsync(CreateExpense("Second"));

        await repository.DeleteAsync(2);

        var third = await repository.AddAsync(CreateExpense("Third"));

        third.Value.Id.Should().Be(3);
    }

    [Fact]
    public async Task AddAsync_WithDuplicateId_ReturnsConflict()
    {
        var repository = CreateRepository();
        var expense = CreateExpense() with { Id = 1 };

        var first = await repository.AddAsync(expense);
        var second = await repository.AddAsync(expense);

        first.IsError.Should().BeFalse();
        second.IsError.Should().BeTrue();
        second.FirstError.Type.Should().Be(ErrorType.Conflict);
    }

    [Fact]
    public async Task GetAllAsync_WithMissingFile_ReturnsEmptyList()
    {
        var result = await CreateRepository().GetAllAsync(ExpenseFilter.All);

        result.IsError.Should().BeFalse();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_WithEmptyFile_ReturnsEmptyList()
    {
        await File.WriteAllTextAsync(FilePath, string.Empty);

        var result = await CreateRepository().GetAllAsync(ExpenseFilter.All);

        result.IsError.Should().BeFalse();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_AppliesMonthYearAndCategoryFilters()
    {
        var repository = CreateRepository();

        await repository.AddAsync(CreateExpense(
            "August food",
            10m,
            "Food",
            new DateOnly(2026, 8, 1)));
        await repository.AddAsync(CreateExpense(
            "August travel",
            20m,
            "Travel",
            new DateOnly(2026, 8, 2)));
        await repository.AddAsync(CreateExpense(
            "September food",
            30m,
            "Food",
            new DateOnly(2026, 9, 1)));
        await repository.AddAsync(CreateExpense(
            "Last year food",
            40m,
            "Food",
            new DateOnly(2025, 8, 1)));

        var august = await repository.GetAllAsync(
            new ExpenseFilter(8, 2026));
        var food = await repository.GetAllAsync(
            new ExpenseFilter(null, null, "food"));
        var augustFood = await repository.GetAllAsync(
            new ExpenseFilter(8, 2026, "Food"));

        august.Value.Should().HaveCount(2);
        food.Value.Should().HaveCount(3);
        augustFood.Value.Should().ContainSingle()
            .Which.Description.Should().Be("August food");
    }

    [Fact]
    public async Task UpdateAsync_PreservesCreatedAtAndPersistsChanges()
    {
        var repository = CreateRepository();
        var added = await repository.AddAsync(CreateExpense("Original"));
        var expense = added.Value with
        {
            Description = "Updated",
            Amount = 35m,
            UpdatedAt = added.Value.UpdatedAt.AddMinutes(5)
        };

        var updateResult = await repository.UpdateAsync(expense);

        updateResult.IsError.Should().BeFalse();

        var reloaded = CreateRepository();
        var getResult = await reloaded.GetByIdAsync(expense.Id);

        getResult.Value.Description.Should().Be("Updated");
        getResult.Value.Amount.Should().Be(35m);
        getResult.Value.CreatedAt.Should().Be(expense.CreatedAt);
        getResult.Value.UpdatedAt.Should().Be(expense.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_WithUnknownExpense_ReturnsNotFound()
    {
        var expense = CreateExpense() with { Id = 99 };

        var result = await CreateRepository().UpdateAsync(expense);

        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task DeleteAsync_RemovesExpenseFromDisk()
    {
        var repository = CreateRepository();
        var added = await repository.AddAsync(CreateExpense());

        var deleteResult = await repository.DeleteAsync(added.Value.Id);

        deleteResult.IsError.Should().BeFalse();

        var reloaded = CreateRepository();
        var getResult = await reloaded.GetByIdAsync(added.Value.Id);

        getResult.IsError.Should().BeTrue();
        getResult.FirstError.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task DeleteAsync_WithUnknownId_ReturnsNotFound()
    {
        var result = await CreateRepository().DeleteAsync(99);

        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.NotFound);
    }
}
#endregion