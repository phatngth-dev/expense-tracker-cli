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

#region JsonExpenseRepositoryValidation.Persistence.Spec
public sealed partial class JsonExpenseRepositoryValidationSpec
{
    public static TheoryData<string, string> CorruptDocuments => new()
    {
        {
            """
            [null]
            """,
            "storage.expense.null"
        },
        {
            """
            [
              {
                "id": 0,
                "description": "Lunch",
                "amount": 20,
                "category": "Food",
                "date": "2026-08-06",
                "createdAt": "2026-08-06T00:00:00Z",
                "updatedAt": "2026-08-06T00:00:00Z"
              }
            ]
            """,
            "storage.expense.id"
        },
        {
            """
            [
              {
                "id": 1,
                "description": "",
                "amount": 20,
                "category": "Food",
                "date": "2026-08-06",
                "createdAt": "2026-08-06T00:00:00Z",
                "updatedAt": "2026-08-06T00:00:00Z"
              }
            ]
            """,
            "storage.expense.description"
        },
        {
            """
            {
              "version": 1,
              "nextExpenseId": 1,
              "expenses": [],
              "budgets": [null]
            }
            """,
            "storage.budget.null"
        },
        {
            """
            {
              "version": 1,
              "nextExpenseId": 1,
              "expenses": [],
              "budgets": [
                {
                  "year": 2026,
                  "month": 13,
                  "amount": 100,
                  "createdAt": "2026-08-06T00:00:00Z",
                  "updatedAt": "2026-08-06T00:00:00Z"
                }
              ]
            }
            """,
            "storage.budget.invalid"
        },
        {
            """
            {
              "version": 1,
              "nextExpenseId": 1,
              "expenses": [],
              "budgets": [
                {
                  "year": 2026,
                  "month": 8,
                  "amount": 100,
                  "createdAt": "2026-08-06T00:00:00Z",
                  "updatedAt": "2026-08-06T00:00:00Z"
                },
                {
                  "year": 2026,
                  "month": 8,
                  "amount": 200,
                  "createdAt": "2026-08-06T00:00:00Z",
                  "updatedAt": "2026-08-06T00:00:00Z"
                }
              ]
            }
            """,
            "storage.budget.duplicate"
        }
    };

    [Theory]
    [MemberData(nameof(CorruptDocuments))]
    public async Task GetAllAsync_WithCorruptDocument_ReturnsStorageError(
        string json,
        string expectedCode)
    {
        await File.WriteAllTextAsync(FilePath, json);

        var repository = new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath));

        var result = await repository.GetAllAsync(ExpenseFilter.All);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedCode);
    }

    [Fact]
    public async Task GetAllAsync_WithWhitespaceOnlyFile_ReturnsEmptyList()
    {
        await File.WriteAllTextAsync(FilePath, "   \n\t  ");

        var result = await new JsonExpenseRepository(new FixedExpenseTrackerStorage(FilePath))
            .GetAllAsync(ExpenseFilter.All);

        result.IsError.Should().BeFalse();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public void GetDataFilePath_WithNullConfiguration_Throws()
    {
        var act = () => new ExpenseTrackerStorage(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void GetDataFilePath_WithHomeOnly_ExpandsToUserProfile()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [ExpenseTrackerStorage.DataFileEnvironmentVariable] = "~"
            })
            .Build();

        var result = new ExpenseTrackerStorage(configuration).GetDataFilePath();

        result.IsError.Should().BeFalse();
        result.Value.Should().Be(Path.GetFullPath(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)));
    }
}
#endregion