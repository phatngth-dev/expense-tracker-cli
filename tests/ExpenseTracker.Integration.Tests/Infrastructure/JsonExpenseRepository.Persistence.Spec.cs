using System.Text.Json;

using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure.Persistence;
using ExpenseTracker.Integration.Tests.Fakes;

using Xunit;

namespace ExpenseTracker.Integration.Tests.Infrastructure;

#region JsonExpenseRepository.Persistence.Spec
public sealed partial class JsonExpenseRepositorySpec
{
    [Fact]
    public async Task GetAllAsync_WithLegacyExpenseArray_LoadsExpenses()
    {
        var json =
            """
            [
              {
                "id": 7,
                "description": "Legacy lunch",
                "amount": 12.5,
                "category": "Food",
                "date": "2024-08-06",
                "createdAt": "2024-08-06T00:00:00Z",
                "updatedAt": "2024-08-06T00:00:00Z"
              }
            ]
            """;

        await File.WriteAllTextAsync(FilePath, json);

        var repository = CreateRepository();
        var loaded = await repository.GetAllAsync(ExpenseFilter.All);

        loaded.Value.Should().ContainSingle()
            .Which.Description.Should().Be("Legacy lunch");

        var added = await repository.AddAsync(CreateExpense("New lunch"));

        added.Value.Id.Should().Be(8);
    }

    [Fact]
    public async Task GetAllAsync_WithMalformedJson_ReturnsStorageError()
    {
        await File.WriteAllTextAsync(FilePath, "{ this is not json");

        var repository = CreateRepository();

        var result = await repository.GetAllAsync(ExpenseFilter.All);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("storage.document.corrupt");
    }

    [Fact]
    public async Task GetAllAsync_WithDuplicateIds_ReturnsStorageError()
    {
        var json =
            """
            [
              {
                "id": 1,
                "description": "First",
                "amount": 10,
                "category": "Food",
                "date": "2024-08-06",
                "createdAt": "2024-08-06T00:00:00Z",
                "updatedAt": "2024-08-06T00:00:00Z"
              },
              {
                "id": 1,
                "description": "Second",
                "amount": 20,
                "category": "Food",
                "date": "2024-08-07",
                "createdAt": "2024-08-07T00:00:00Z",
                "updatedAt": "2024-08-07T00:00:00Z"
              }
            ]
            """;

        await File.WriteAllTextAsync(FilePath, json);

        var repository = CreateRepository();

        var result = await repository.GetAllAsync(ExpenseFilter.All);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("storage.expense.duplicate-id");
    }

    [Fact]
    public async Task GetAllAsync_WithInvalidAmount_ReturnsStorageError()
    {
        var json =
            """
            [
              {
                "id": 1,
                "description": "Invalid",
                "amount": 0,
                "category": "Food",
                "date": "2024-08-06",
                "createdAt": "2024-08-06T00:00:00Z",
                "updatedAt": "2024-08-06T00:00:00Z"
              }
            ]
            """;

        await File.WriteAllTextAsync(FilePath, json);

        var repository = CreateRepository();

        var result = await repository.GetAllAsync(ExpenseFilter.All);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("storage.expense.amount");
    }

    [Fact]
    public async Task AddAsync_DoesNotLeaveTemporaryFileBehind()
    {
        await CreateRepository().AddAsync(CreateExpense());

        File.Exists(FilePath + ".tmp").Should().BeFalse();
        Directory.GetFiles(_directory).Should().ContainSingle();
    }

    [Fact]
    public void Constructor_WithEmptyPath_Throws()
    {
        var act = () => new JsonExpenseRepository(
            new FixedExpenseTrackerStorage("  "));

        act.Should().Throw<InvalidOperationException>();
    }
}
#endregion