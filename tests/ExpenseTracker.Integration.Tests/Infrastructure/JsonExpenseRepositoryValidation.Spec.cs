using System.Text.Json;

using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Common.Errors;
using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure.Configuration;
using ExpenseTracker.Application.Infrastructure.Persistence;

using Microsoft.Extensions.Configuration;

using Xunit;

namespace ExpenseTracker.Integration.Tests.Infrastructure;

#region JsonExpenseRepositoryValidation.Spec
public sealed partial class JsonExpenseRepositoryValidationSpec : IDisposable
{
    private readonly string _directory;

    public JsonExpenseRepositoryValidationSpec()
    {
        _directory = Path.Combine(
            Path.GetTempPath(),
            "expense-tracker-tests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_directory);
    }

    private string FilePath => Path.Combine(_directory, "expenses.json");

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

}
#endregion