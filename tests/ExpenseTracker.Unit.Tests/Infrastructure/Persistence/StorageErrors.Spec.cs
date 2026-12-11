using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Common.Errors;
using ExpenseTracker.Application.Common.Messages;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Infrastructure.Persistence;

#region StorageErrors.Spec
public sealed class StorageErrorsSpec
{
    [Fact]
    public void StorageErrors_HaveStableCodesAndDescriptions()
    {
        var errors = new[]
        {
            StorageErrors.Expense.Null,
            StorageErrors.Expense.InvalidId,
            StorageErrors.Expense.DuplicateIds,
            StorageErrors.Expense.InvalidAmount,
            StorageErrors.Expense.EmptyDescription,
            StorageErrors.Budget.Null,
            StorageErrors.Budget.Invalid,
            StorageErrors.Budget.Duplicate,
            StorageErrors.WriteFailed("Simulated write failure.")
        };

        errors.Should().OnlyContain(error => error.Type == ErrorType.Failure);
        errors.Select(error => error.Code).Should().OnlyHaveUniqueItems();
        errors.Select(error => error.Code).Should().OnlyContain(code => code.Contains('.'));
        errors.Select(error => error.Description)
            .Should().OnlyContain(message => !string.IsNullOrWhiteSpace(message));
        errors.Select(error => error.Description)
            .Should().Contain(description => description.Contains("120"));
    }
}
#endregion